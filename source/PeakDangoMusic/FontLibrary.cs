using TMPro;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace PeakDangoMusic;

internal sealed class FontLibrary
{
    internal sealed class Choice
    {
        internal string Path="",Label="";
    }
    internal readonly List<Choice> Choices=new();
    internal string Status="";
    Task<(List<Choice> Choices,string Status)>? pending;
    string pendingFolder="";
    internal FontLibrary(string folder){Refresh(folder);}
    internal void Refresh(string folder)
    {
        if(pending is {IsCompleted:false} && folder==pendingFolder)return;
        pendingFolder=folder;
        Choices.Clear();
        Choices.Add(new Choice{Label="系统默认字体"});
        Status="正在扫描字体";
        pending=Task.Run(()=>Scan(folder));
    }
    internal void ReadReady()
    {
        if(pending is not {IsCompleted:true})return;
        var completed=pending;
        pending=null;
        try
        {
            var result=completed.GetAwaiter().GetResult();
            Choices.Clear();
            Choices.AddRange(result.Choices);
            Status=result.Status;
        }
        catch(Exception error){Status="字体扫描失败："+error.Message;}
    }
    static (List<Choice> Choices,string Status) Scan(string folder)
    {
        var choices=new List<Choice>{new Choice{Label="系统默认字体"}};
        try
        {
            if(!Directory.Exists(folder))return (choices,"可填写字体目录并刷新。");
            foreach(string path in Directory.EnumerateFiles(folder,"*",SearchOption.AllDirectories)
                .Where(HasFontExtension)
                .OrderBy(p=>System.IO.Path.GetFileName(p),StringComparer.OrdinalIgnoreCase).Take(2000))
                choices.Add(new Choice{Path=path,Label=System.IO.Path.GetFileNameWithoutExtension(path)});
            return (choices,"已找到 "+(choices.Count-1)+" 个本地字体");
        }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException or ArgumentException)
        {return (choices,"字体扫描失败："+e.Message);}
    }
    static bool HasFontExtension(string path)
    {
        string extension=System.IO.Path.GetExtension(path);
        return extension.Equals(".ttf",StringComparison.OrdinalIgnoreCase) ||
            extension.Equals(".otf",StringComparison.OrdinalIgnoreCase) ||
            extension.Equals(".ttc",StringComparison.OrdinalIgnoreCase);
    }
    internal static bool IsFont(string path)=>File.Exists(path)&&HasFontExtension(path);
    internal static TMP_FontAsset Load(string path)
    {
        var asset=TMP_FontAsset.CreateFontAsset(path,0,64,8,GlyphRenderMode.SDFAA,1024,1024);
        if(asset==null)throw new InvalidOperationException("无法读取所选字体");
        asset.isMultiAtlasTexturesEnabled=true;return asset;
    }
    internal sealed class Asset : IDisposable
    {
        internal TMP_FontAsset Main=null!;
        readonly List<TMP_FontAsset> owned=new();
        internal Asset(string selected)
        {
            try
            {
                if(!IsFont(selected))throw new IOException("所选字体文件不存在");
                Main=Load(selected);owned.Add(Main);
                if(Main.material==null||!Main.material.shader.isSupported)throw new InvalidOperationException("字体材质不可用");
                Main.fallbackFontAssetTable??=new List<TMP_FontAsset>();
                foreach(string name in new[]{"msyh.ttc","malgun.ttf","arial.ttf"})
                {
                    string path=System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts),name);
                    if(!File.Exists(path))continue;
                    try{var fallback=Load(path);owned.Add(fallback);Main.fallbackFontAssetTable.Add(fallback);}catch(Exception){}
                }
            }
            catch{Dispose();throw;}
        }
        public void Dispose()
        {
            foreach(var asset in owned){foreach(var texture in asset.atlasTextures)if(texture!=null)UnityEngine.Object.Destroy(texture);if(asset.material!=null)UnityEngine.Object.Destroy(asset.material);UnityEngine.Object.Destroy(asset);}
            owned.Clear();
        }
    }
}
