using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Collections.Generic;
using System.Web.Script.Serialization;

[assembly:AssemblyVersion("2.0.0.0")]
public class Entry { public string original, traduzido; }
public class ImagePatch { public string name, original, pt; public Tile[] tiles; }
public class Tile { public int offset,row; public string data; }

public class Patch {
    public const string Script=@"script\extracted\extracted_script.res";
    public static Encoding Cp=Encoding.GetEncoding(1252,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
    static Stream Resource(string name) { return Assembly.GetExecutingAssembly().GetManifestResourceStream(name); }
    public Dictionary<string,Entry> map;
    Dictionary<string,byte[]> files=new Dictionary<string,byte[]>();
    ImagePatch[] graphics;
    public string[] lines;
    public string backup;
    public bool steam;
    public Patch(bool steamBuild=false) {
        steam=steamBuild;
        var json=new JavaScriptSerializer();
        using(var r=new StreamReader(Resource("map"))) map=json.Deserialize<Dictionary<string,Entry>>(r.ReadToEnd());
        if(steam){
            using(var r=new StreamReader(Resource("steamMap")))
                foreach(var pair in json.Deserialize<Dictionary<string,Entry>>(r.ReadToEnd()))map[pair.Key]=pair.Value;
        }
        using(var zip=new ZipArchive(Resource(steam?"steamPatch":"patch"))) {
            foreach(var k in map.Keys) {
                if(Path.IsPathRooted(k)||k.Contains("..")) throw new InvalidDataException(k);
                using(var src=zip.GetEntry(k.Replace('\\','/')).Open())
                using(var ms=new MemoryStream()) { src.CopyTo(ms); files[k]=ms.ToArray(); }
                Check(Hash(files[k])==map[k].traduzido,k);
            }
            using(var r=new StreamReader(new GZipStream(zip.GetEntry("rotulos.json.gz").Open(),CompressionMode.Decompress)))
                graphics=json.Deserialize<ImagePatch[]>(r.ReadToEnd());
        }
        foreach(var p in graphics) {
            Check(new[]{"mainmenu","SelCmp","Progress"}.Contains(p.name),p.name);
            map.Add(@"int6x4\"+p.name+".dds",new Entry{original=p.original,traduzido=p.pt});
        }
        lines=Split(files[Script]);
        Check(map.Count==46 && lines.Length==13837,"Pacote incompleto");
    }
    static string[] Split(byte[] data) {return Cp.GetString(data).Split(new[]{"\r\n"},StringSplitOptions.None);}
    static void Check(bool ok,string message) {if(!ok) throw new InvalidDataException(message);}
    static string Hash(byte[] data,bool image=false) {
        using(HashAlgorithm h=image?(HashAlgorithm)SHA256.Create():MD5.Create())
            return BitConverter.ToString(h.ComputeHash(data)).Replace("-","").ToLowerInvariant();
    }
    static string Digest(string k,byte[] data){return Hash(data,k.EndsWith(".dds"));}
    static string Markers(string s) {
        return string.Join(" ",Regex.Matches(s,@"%[0-9]*(?:,[0-9]+)?[a-zA-Z?]|[|{}_*~$]|\\n|\[\w+\]").Cast<Match>().Select(m=>m.Value).OrderBy(x=>x));
    }
    public void Validate(int i,string s) {
        Check(i>=2 && i<lines.Length && i%4==2 && !string.IsNullOrWhiteSpace(s) && !s.Contains("\r") && !s.Contains("\n") && !s.Contains("\0"),"Fala inválida. Use uma única linha.");
        Check(Markers(lines[i-1])==Markers(s),"Preserve os marcadores do original, inclusive $, _, * e \\n.");
        Cp.GetBytes(s);
    }
    public byte[] ScriptBytes(){return Cp.GetBytes(string.Join("\r\n",lines));}
    public void LoadEdited(byte[] data){
        var other=Split(data);
        Check(other.Length==lines.Length,"Roteiro incompatível.");
        for(int i=0;i<other.Length;i++){
            if(i%4==2) Validate(i,other[i]);
            else Check(other[i]==lines[i],"Estrutura do roteiro alterada.");
        }
        lines=other;
    }
    byte[] Translate(string k,byte[] original){
        if(k==Script)return ScriptBytes();
        if(files.ContainsKey(k))return files[k];
        var p=graphics.Single(x=>k==@"int6x4\"+x.name+".dds");
        var data=(byte[])original.Clone();
        int stride=BitConverter.ToInt32(data,16)*4;
        foreach(var t in p.tiles){
            var b=Convert.FromBase64String(t.data);
            for(int i=0,j=t.offset;i<b.Length;i+=t.row,j+=stride)Array.Copy(b,i,data,j,t.row);
        }
        Check(Digest(k,data)==map[k].traduzido,k);
        return data;
    }
    // Verificação sem gravação. Só aceita o conjunto completo em inglês ou em português.
    public string Inspect(string root){
        Check(File.Exists(Path.Combine(root,"re2.exe")),"Selecione a pasta que contém re2.exe.");
        var db=Path.Combine(root,@"resource\std.set");
        if(File.Exists(db)){
            var hdb=Hash(File.ReadAllBytes(db));
            var known=map[@"resource\std.set"];
            if(hdb!=known.original && hdb!=known.traduzido){
                var other=new Patch(!steam);
                var alt=other.map[@"resource\std.set"];
                Check(hdb==alt.original||hdb==alt.traduzido,"Base de dados incompatível. Confira a versão e o idioma.");
                steam=other.steam;map=other.map;files=other.files;lines=other.lines;
            }
        }
        var bad=new List<string>();
        int en=0,pt=0;
        foreach(var k in map.Keys) {
            string path=Path.Combine(root,k);
            if(!File.Exists(path)){bad.Add(k);continue;}
            var b=File.ReadAllBytes(path);
            var h=Digest(k,b);
            if(h==map[k].original)en++;
            else if(h==map[k].traduzido)pt++;
            else if(k==Script){try{LoadEdited(b);pt++;}catch(InvalidDataException){bad.Add(k);}}
            else bad.Add(k);
        }
        Check(bad.Count==0,"Arquivos incompatíveis ou ausentes ("+bad.Count+")\n"+string.Join("\n",bad.Take(8)));
        Check(en==46||pt==46,"Instalação mista. Restaure o jogo em inglês pela loja antes de aplicar.");
        if(pt==46)LoadEdited(File.ReadAllBytes(Path.Combine(root,Script)));
        return en==46?"Inglês":"PT-BR";
    }
    public void Apply(string root,bool restore,bool edits){
        Check(System.Diagnostics.Process.GetProcessesByName("re2").Length==0,"Feche o jogo antes de continuar.");
        var verify=new Patch();
        string state=verify.Inspect(root);
        Check(state==(restore||edits?"PT-BR":"Inglês"),"Confira o idioma instalado antes de continuar.");
        string home=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"RE2-PTBR",Hash(Encoding.UTF8.GetBytes(Path.GetFullPath(root).ToUpperInvariant())));
        string originals=Path.Combine(home,"Originais");
        var before=new Dictionary<string,byte[]>();
        var after=new Dictionary<string,byte[]>();
        foreach(var k in map.Keys){
            if(edits && k!=Script)continue;
            var b=File.ReadAllBytes(Path.Combine(root,k));
            before[k]=b;
            if(restore){
                var src=Path.Combine(originals,k);
                Check(File.Exists(src),"Backup original indisponível. Use o reparo da loja.");
                after[k]=File.ReadAllBytes(src);
                Check(Digest(k,after[k])==map[k].original,"Backup divergente em "+k);
            }else{
                if(!edits)Check(Digest(k,b)==map[k].original,k);
                after[k]=Translate(k,b);
            }
        }
        backup=restore||edits?Path.Combine(home,DateTime.Now.ToString("yyyyMMdd-HHmmss-fff")):originals;
        foreach(var k in before.Keys){
            var copy=Path.Combine(backup,k);
            Directory.CreateDirectory(Path.GetDirectoryName(copy));
            if(!File.Exists(copy))File.WriteAllBytes(copy,before[k]);
            Check(File.ReadAllBytes(copy).SequenceEqual(before[k]),"Backup inválido em "+k);
        }
        var done=new List<string>();
        try {
            foreach(var k in after.Keys){
                string path=Path.Combine(root,k);
                Check(File.ReadAllBytes(path).SequenceEqual(before[k]),"Arquivo em uso ou modificado em "+k);
                using(var f=new FileStream(path,FileMode.Open,FileAccess.Write,FileShare.None)){
                    done.Add(k);
                    f.SetLength(0);
                    f.Write(after[k],0,after[k].Length);
                }
                Check(File.ReadAllBytes(path).SequenceEqual(after[k]),k);
            }
        }catch{
            foreach(var k in done)File.WriteAllBytes(Path.Combine(root,k),before[k]);
            throw;
        }
    }
}

public class Editor:Form {
    Patch p=new Patch();
    TextBox path=new TextBox(),search=new TextBox(),english=new TextBox(),pt=new TextBox();
    ListBox list=new ListBox();
    Label status=new Label(),refLabel=new Label();
    List<int> ids=new List<int>();
    string state="",root="";
    Button install,restore,save;
    byte[] loaded;
    [STAThread] public static void Main(){
        Application.EnableVisualStyles();
        try {Application.Run(new Editor());} catch(Exception ex){MessageBox.Show(ex.Message,"RE2 • Editor");}
    }
    T Put<T>(T c,int x,int y,int w,int h) where T:Control {
        c.SetBounds(x,y,w,h); Controls.Add(c); return c;
    }
    Button ActionButton(string title,int x,int y,int w,Action a){
        var b=Put(new Button{Text=title,FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(25,90,75),ForeColor=Color.White},x,y,w,36);
        b.Click+=(s,e)=>{try{a();}catch(Exception ex){MessageBox.Show(ex.Message,"Não foi possível concluir",MessageBoxButtons.OK,MessageBoxIcon.Warning);}};
        return b;
    }
    public Editor(){
        Text="Restaurant Empire II   •   Editor PT-BR 2.0";
        Font=new Font("Segoe UI",10); BackColor=Color.FromArgb(247,245,238);
        ForeColor=Color.FromArgb(33,52,48); ClientSize=new Size(930,650);
        StartPosition=FormStartPosition.CenterScreen; FormBorderStyle=FormBorderStyle.FixedSingle; MaximizeBox=false;
        Put(new Label{Text="Restaurant Empire II    /    Tradução e diálogos",Font=new Font("Segoe UI",17,FontStyle.Bold)},22,15,880,44);
        Put(path,24,69,590,30);
        path.TextChanged+=(s,e)=>{state="";UpdateButtons();};
        ActionButton("Escolher pasta",628,63,136,delegate{
            using(var d=new OpenFileDialog{Filter="Restaurant Empire II|re2.exe",Title="Selecione re2.exe na pasta do jogo"})
                if(d.ShowDialog()==DialogResult.OK){path.Text=Path.GetDirectoryName(d.FileName);CheckGame();}
        });
        ActionButton("Verificar",774,63,130,CheckGame);
        Put(status,24,115,880,31);
        install=ActionButton("Instalar tradução e botões",24,150,235,()=>Apply(false,false));
        restore=ActionButton("Restaurar inglês",268,150,185,()=>Apply(true,false));
        Put(new Label{Text="GOG 1.26   •   Steam 27309364",TextAlign=ContentAlignment.MiddleRight},458,150,447,36);
        Put(new Label{Text="Buscar por trecho, cenário ou número do bloco"},24,211,410,26);
        Put(search,24,239,403,28);
        Put(list,24,279,403,350);list.HorizontalScrollbar=true;list.IntegralHeight=false;
        Put(refLabel,449,211,460,53);
        Put(new Label{Text="Original em inglês"},449,269,456,26);
        Put(english,449,297,455,109);
        Put(new Label{Text="Português do Brasil"},449,421,456,26);
        Put(pt,449,448,455,114);
        foreach(var box in new[]{english,pt}){box.Multiline=true;box.ScrollBars=ScrollBars.Vertical;}
        english.Height=109;pt.Height=114;english.ReadOnly=true;
        save=ActionButton("Salvar fala no jogo",449,586,221,()=>Apply(false,true));
        ActionButton("Desfazer digitação",681,586,223,SelectLine);
        list.SelectedIndexChanged+=(s,e)=>SelectLine();
        search.TextChanged+=(s,e)=>Filter();
        UpdateButtons();Filter();
    }
    void UpdateButtons(){
        status.Text=state==""?"Selecione re2.exe para conferir os 46 arquivos. A verificação não altera o jogo.":(p.steam?"Steam 27309364":"GOG 1.26")+"   •   46 arquivos conferidos   •   "+state;
        install.Enabled=state=="Inglês";restore.Enabled=save.Enabled=state=="PT-BR";pt.ReadOnly=!save.Enabled;
    }
    void CheckGame(){
        state="";UpdateButtons();
        var temp=new Patch();
        root=Path.GetFullPath(path.Text.Trim().Trim('"'));
        state=temp.Inspect(root);p=temp;loaded=p.ScriptBytes();
        Filter();UpdateButtons();
    }
    void Filter(){
        ids.Clear();list.BeginUpdate();list.Items.Clear();
        for(int i=2;i<p.lines.Length;i+=4){
            string title=((i+2)/4)+"   "+p.lines[i];
            if((title+" "+p.lines[i-2]+" "+p.lines[i-1]).IndexOf(search.Text,StringComparison.OrdinalIgnoreCase)<0)continue;
            ids.Add(i);list.Items.Add(title);
        }
        list.EndUpdate();if(ids.Count>0)list.SelectedIndex=0;else SelectLine();
    }
    void SelectLine(){
        int n=list.SelectedIndex;
        if(n<0){refLabel.Text=english.Text=pt.Text="";return;}
        int i=ids[n];refLabel.Text="Bloco "+((i+2)/4)+" de 3459   •   "+p.lines[i-2];
        english.Text=p.lines[i-1];pt.Text=p.lines[i];
    }
    void Apply(bool undo,bool edit){
        int n=list.SelectedIndex,i=0;
        if(edit){if(n<0)return;i=ids[n];p.Validate(i,pt.Text);}
        string action=undo?"Restaurar os 46 originais do backup":edit?"Salvar esta fala no roteiro":"Instalar a tradução e os botões";
        if(MessageBox.Show(action+" em\n"+root+"?\n\nFeche o jogo antes de continuar. Será feito um backup.",Text,MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
        if((edit||undo)&&!File.ReadAllBytes(Path.Combine(root,Patch.Script)).SequenceEqual(loaded))
            throw new IOException("O roteiro mudou. Verifique a pasta novamente.");
        string old=p.lines[i];
        try{if(edit)p.lines[i]=pt.Text;p.Apply(root,undo,edit);}
        catch{p.lines[i]=old;throw;}
        var backup=p.backup;
        CheckGame();
        if(edit && ids.Contains(i))list.SelectedIndex=ids.IndexOf(i);
        MessageBox.Show("Concluído. Backup em\n"+backup,Text);
    }
}
