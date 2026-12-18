// Windows PowerShell 5.1 / .NET Framework. No download or administrator request.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using Microsoft.Win32.SafeHandles;

public static class CkfPatch {
    const long Limit = 536870912;
    static readonly string[] BasePaths = {
        "CyberKnights_Data/StreamingAssets/Locales/zh-CN.json",
        "CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/735c930b6d62a5600e84bfa8a8b9dbb6.bundle",
        "CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/137c9c9d0e2661b191cb5b5abcb264d0.bundle",
        "CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/56da66cbd81e37886e44ed6c467fca8e.bundle",
    };
    static readonly string[] LegacyImagePaths = {
        "CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/672fb9a7811edcdde218dc5de379c935.bundle",
        "CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/b50ba8b5464ec4de8ea55b111bbad63a.bundle"
    };
    static readonly string[] CurrentImagePaths = {
        "CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/427efad263b7a135a46a33ce3a2f2adf.bundle",
        "CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/b50ba8b5464ec4de8ea55b111bbad63a.bundle"
    };
    static readonly string[] Originals26097464 = {
        "46b39cf4d342bb6901ee7d07e03e6425dcebc92c98e8bd8c76d3473f98218c45",
        "876d7d2963fa00e6752e961d845fe59fb41f3a9c204226c35a74a122e85bc770",
        "9b4db040dcf96a3d123ca23f0716423c7f25aed2596f5952cf8102d53b6464f7",
        "7398233a5ef51249b296057a634b3bc3d5726f102d7435c2199efb566998bbe6",
        "506252c273a6a770a8547d1c299386760fe8f0c05c2f7ba2277e8da2854ae792",
        "b09d2e824819be5a672cc5211b69e2c4e339181426a2c40dcbe2a283e984209f",
    };
    static readonly string[] Originals26138768 = {
        "25d244ba3aa65f5ba4401dbe86095c4dd5b5f8f2469e3e03cc5f0e8d97699921",
        "876d7d2963fa00e6752e961d845fe59fb41f3a9c204226c35a74a122e85bc770",
        "9b4db040dcf96a3d123ca23f0716423c7f25aed2596f5952cf8102d53b6464f7",
        "7398233a5ef51249b296057a634b3bc3d5726f102d7435c2199efb566998bbe6",
        "6fbec86410d658743b498efc3ed071d480b8f96f1603fa61cdd8e577e68dbac4",
        "b09d2e824819be5a672cc5211b69e2c4e339181426a2c40dcbe2a283e984209f",
    };
    static readonly string[] Originals26198171 = {
        "25d244ba3aa65f5ba4401dbe86095c4dd5b5f8f2469e3e03cc5f0e8d97699921",
        "876d7d2963fa00e6752e961d845fe59fb41f3a9c204226c35a74a122e85bc770",
        "7870560393372f4162d75e52b387f0dfc655b4cf91a71b08e6202880e0496bd0",
        "ab461ecfd3641ff9e6f3c65cb328a25f4398699a36f9fc988033acbdddb9cce1",
        "5c0d00b591057234a86e8e1cc4a527dd6591d59baf9215ca585303f38b98e351",
        "7177b7ccde4e3a809c88c6cdd901d47b334a0001cd0af801c7c6155d2625f876",
    };
    static readonly string[] Originals26299178 = {
        "25d244ba3aa65f5ba4401dbe86095c4dd5b5f8f2469e3e03cc5f0e8d97699921",
        "876d7d2963fa00e6752e961d845fe59fb41f3a9c204226c35a74a122e85bc770",
        "20a3232ebbfbdae683075de487fc0b2e6996b671f5bd0fe70f1de2f43b55fbfe",
        "ab461ecfd3641ff9e6f3c65cb328a25f4398699a36f9fc988033acbdddb9cce1",
        "5c0d00b591057234a86e8e1cc4a527dd6591d59baf9215ca585303f38b98e351",
        "c7105dfabe3ff538452404b36ac3ea725c4528f54b6281ea96806516dc2a9cee",
    };
    // Builds whose reviewed image streams are relocated from the 25964281-rc1 evidence.
    static bool Relocated(string build) { return build=="26097464" || build=="26138768" || build=="26151125" || build=="26198171" || build=="26299178" || build=="26350623" || build=="26356887" || build=="26415486" || build=="26509480" || build=="26548517" || build=="26624561" || build=="26706259" || build=="26775569" || build=="26839171" || SharedImageLayout(build); }
    static bool SharedImageLayout(string build) { return build=="26954290" || build=="26999301" || build=="27018064" || build=="27096291" || build=="27212653" || build=="27275743" || build=="27308830" || build=="27486358"; }
    static readonly string[] RelocationIds = {
        "ckf-image:229f9cc082b71e3e35ac8493bc326831a23275e35f8250d1eab95d625da52204",
        "ckf-image:35f5cc5cc055b936df5ba6cf9ece3da2216d315325b57081b52e24b6e72d8805",
        "ckf-image:43991411c1b1c9cb9f5eae019dd770f1e38fa21956c9feed2d8e2356a76dcb1a",
        "ckf-image:462779d03956d564c85cdd5ae1d56cc7705e3dfc32b28bc2f00ca328f7c87419",
        "ckf-image:5839833ff1ea3612c87a05fe4c0395d3cfcb36a8c0565efb6fef705763fcd07d",
        "ckf-image:6c46f4faa8be3818380e8e899c0003a392126dfa830145347f0baf15b05760f8",
        "ckf-image:81217ca4baf4fb79b81a1a4a232b6d3a56fb7a945149d2fe6fd5ae8bf0d4416c",
        "ckf-image:8f86df2a12380c113d23a6a87f32b98e08c8354ebf0c7c26a507d44390fad5cd",
        "ckf-image:959312b069b2623dfad1a642f3f130aac7b578357eefcc7d8dd151a0f9dec709",
        "ckf-image:962554279f206d7f3b54433efbbff3334408cd1ee5073cc6f183786eecf8c631",
        "ckf-image:c08ef01819bdac7c2aab9987fe6ccd72c066da7d0edbb5b1ff99a4cf9104ce5d",
        "ckf-image:cdd3e1ed2e58a935c83dc0d06c7e6c13de1a2a2fed97b0a9e7232fe7e42fd353",
        "ckf-image:d32acc60a653bf9c704dcd7a7ac4747f0e3c06844837f3fdff6dc2a1c4746fe2",
        "ckf-image:d4a5d3d283108352084f19c27bbf52b35738bc012f2312f342fac689ce0f7ea7",
        "ckf-image:da5c48a987c641e264fb2fdf43f53223dd11a49ce3a31fc2eb72b602135920ad",
        "ckf-image:e2e6c28b3728ed018900074010c260f450b4951b7d80d73a62c42f4c725c7ab5",
    };
    static readonly string[] RelocationScopeIds = {
        "ckf-image:10fa5342868340bff4037730a670069c2e6e4eef7bf090150f2780354c248e71",
        "ckf-image:229f9cc082b71e3e35ac8493bc326831a23275e35f8250d1eab95d625da52204",
        "ckf-image:34a9bbe24b1b4befdd3cf4a26824fb71a17d5cfa3455d53a7ae28ece0dd5a08f",
        "ckf-image:35f5cc5cc055b936df5ba6cf9ece3da2216d315325b57081b52e24b6e72d8805",
        "ckf-image:39f90ba38f882d2e11c171055e5a61d20cc9b5ffcf525ac450793bd43c2d7b26",
        "ckf-image:43991411c1b1c9cb9f5eae019dd770f1e38fa21956c9feed2d8e2356a76dcb1a",
        "ckf-image:462779d03956d564c85cdd5ae1d56cc7705e3dfc32b28bc2f00ca328f7c87419",
        "ckf-image:4cd44412ec186759eb6f8b53f5f7e82d2b075e863440694f085a4f9b888e84e8",
        "ckf-image:5839833ff1ea3612c87a05fe4c0395d3cfcb36a8c0565efb6fef705763fcd07d",
        "ckf-image:66a6e0d543860a4e38e193737acbf195c6f9c40864a667ff0f8166443364e0d6",
        "ckf-image:6a97d5c1701bdaff024f3ebb86bcacaa4f5c7a3c61b3255fea0407b3587c88e7",
        "ckf-image:6c46f4faa8be3818380e8e899c0003a392126dfa830145347f0baf15b05760f8",
        "ckf-image:81217ca4baf4fb79b81a1a4a232b6d3a56fb7a945149d2fe6fd5ae8bf0d4416c",
        "ckf-image:8d14daa5de7063d4c59364a3e419bd7154657e0aaa042ad0b0610e87343b514a",
        "ckf-image:8f86df2a12380c113d23a6a87f32b98e08c8354ebf0c7c26a507d44390fad5cd",
        "ckf-image:959312b069b2623dfad1a642f3f130aac7b578357eefcc7d8dd151a0f9dec709",
        "ckf-image:962554279f206d7f3b54433efbbff3334408cd1ee5073cc6f183786eecf8c631",
        "ckf-image:9a9baef7b49fd2ee66f8f76fdad6bc545e1e4faac86f997ffb34259cd6027200",
        "ckf-image:9ba86746f425e1c9fd0dcfcd68f737a6991d0c45f83c76a0f933b649971d9007",
        "ckf-image:c08ef01819bdac7c2aab9987fe6ccd72c066da7d0edbb5b1ff99a4cf9104ce5d",
        "ckf-image:c1dfb8444300f56f8878a922f6f7cc1b26b823a3cb1a3ec900d595fdfcb0de4e",
        "ckf-image:c9773b7be4d773f10eff76701a65872660a3b0cff7a059638f7e27e9226401e9",
        "ckf-image:cd1971a4c5e7966a9c190a1b3401f39b927f187f0b2325875ec8bbe5ec6ee1e3",
        "ckf-image:cdd3e1ed2e58a935c83dc0d06c7e6c13de1a2a2fed97b0a9e7232fe7e42fd353",
        "ckf-image:d0b4328542a83b41f8e3af60af6fc4abd0b91eb63214bc2258e799afa6681c69",
        "ckf-image:d32acc60a653bf9c704dcd7a7ac4747f0e3c06844837f3fdff6dc2a1c4746fe2",
        "ckf-image:d4a5d3d283108352084f19c27bbf52b35738bc012f2312f342fac689ce0f7ea7",
        "ckf-image:d8dce10299f163f564e360a4ff8445b0935cee1804aad2be20dd38e4bd5510ec",
        "ckf-image:da5c48a987c641e264fb2fdf43f53223dd11a49ce3a31fc2eb72b602135920ad",
        "ckf-image:e2e6c28b3728ed018900074010c260f450b4951b7d80d73a62c42f4c725c7ab5",
        "ckf-image:f07c6b2b1446d03d4d2dc543584f7ff1bac92727dcff305f4fa490d9a8276632",
        "ckf-image:f54efe3c47127023886e8b7b0177d5a4ac064a739577e7bfc7dca692665cb6fc",
        "ckf-image:f9cb0933f1e81af8cc9b0d9ba4a308f110c7af7ca98285c60ee119b3077360b6",
    };
    static readonly string[] Guards = {
        "CyberKnights_Data/StreamingAssets/Locales/en-US.json",
        "CyberKnights_Data/StreamingAssets/aa/catalog.bin"
    };
    [StructLayout(LayoutKind.Sequential)] struct FileInfo {
        public uint Attributes;
        public System.Runtime.InteropServices.ComTypes.FILETIME Creation, Access, Write;
        public uint Volume, SizeHigh, SizeLow, Links, IndexHigh, IndexLow;
    }
    [DllImport("kernel32.dll", SetLastError=true)]
    static extern bool GetFileInformationByHandle(SafeFileHandle file, out FileInfo info);
    sealed class Row {
        public string Path, Before, After, Payload, PayloadHash;
        public long BeforeSize, AfterSize, PayloadSize;
    }
    sealed class Manifest {
        public string Id;
        public string PartialImageNotice;
        public Row[] Files;
        public Dictionary<string,string> Guards;
    }
    sealed class Conflict : IOException { public Conflict(string message) : base(message) {} }
    sealed class GuardLock : IDisposable {
        readonly List<FileStream> streams=new List<FileStream>();
        public GuardLock(string game,Manifest m) {
            try {
                foreach(string path in Guards) streams.Add(new FileStream(At(game,path),FileMode.Open,FileAccess.Read,FileShare.Read));
                CheckGuards(game,m);
            } catch { Dispose(); throw; }
        }
        public void Dispose() { foreach(var s in streams) s.Dispose(); }
    }
    static void Require(bool ok, string message) { if (!ok) throw new InvalidOperationException(message); }
    static string Text(Dictionary<string,object> o, string key) {
        object v; Require(o.TryGetValue(key,out v) && v is string,"Invalid manifest field: " + key);
        return (string)v;
    }
    static long Number(Dictionary<string,object> o, string key) {
        object v; Require(o.TryGetValue(key,out v) && (v is int || v is long),"Invalid number: " + key);
        long n=Convert.ToInt64(v); Require(n>=0 && n<=Limit,"Number outside limit: " + key); return n;
    }
    static string DigestField(Dictionary<string,object> o, string key) {
        string s=Text(o,key); Require(Regex.IsMatch(s,"\\A[0-9a-f]{64}\\z"),"Invalid hash"); return s;
    }
    static HashSet<string> ImageIds(Dictionary<string,object> status,string key,int count) {
        object value; Require(status.TryGetValue(key,out value),"Missing image IDs: "+key);
        var values=value as object[]; Require(values!=null && values.Length==count,"Wrong image count: "+key);
        var found=new HashSet<string>(StringComparer.Ordinal);
        foreach(object item in values) Require(item is string && Regex.IsMatch((string)item,"\\Ackf-image:[0-9a-f]{64}\\z") && found.Add((string)item),"Invalid/duplicate image ID: "+key);
        return found;
    }
    static Manifest ReadManifest(string path) {
        Safe(path); Require(new System.IO.FileInfo(path).Length < 1048576,"Manifest too large");
        var json=new JavaScriptSerializer();
        var root=json.DeserializeObject(File.ReadAllText(path,Encoding.UTF8)) as Dictionary<string,object>;
        Require(root!=null,"Invalid manifest");
        string format=Text(root,"format");
        bool fileLore=format=="ckf-distribution-v3";
        Require(format=="ckf-distribution-v1" || format=="ckf-distribution-v2" || fileLore,"Unsupported manifest");
        string build=Text(root,"steam_build"); long revision=Number(root,"revision");
        if(fileLore) Require(SharedImageLayout(build) && (build=="27018064" || build=="27096291" || build=="27212653" || build=="27275743" || build=="27308830" || build=="27486358" || revision>0) && root.ContainsKey("image_status"),"Invalid file-lore profile");
        Require(Regex.IsMatch(build,"\\A[1-9][0-9]{0,19}\\z") && revision<=9999,"Invalid version");
        string id=build+(revision==0 ? "" : "-rc"+revision);
        Require(Text(root,"patch_id")==id,"Inconsistent version");
        if(build=="26097464") Require(format=="ckf-distribution-v2" && Text(root,"game_version")=="2.7.99","26097464 requires its six-file image profile");
        if(build=="26138768") Require(format=="ckf-distribution-v2" && Text(root,"game_version")=="2.7.101","26138768 requires its six-file image profile");
        if(build=="26151125") Require(format=="ckf-distribution-v2" && Text(root,"game_version")=="2.7.103","26151125 requires its six-file image profile");
        if(build=="26198171") Require(format=="ckf-distribution-v2" && Text(root,"game_version")=="2.7.105","26198171 requires its six-file image profile");
        if(build=="26299178") Require(format=="ckf-distribution-v2" && Text(root,"game_version")=="2.7.107","26299178 requires its six-file image profile");
        if(build=="26350623") Require(format=="ckf-distribution-v2" && Text(root,"game_version")=="2.7.109","26350623 requires its six-file image profile");
        if(build=="26356887") Require(format=="ckf-distribution-v2" && Text(root,"game_version")=="2.7.111","26356887 requires its six-file image profile");
        if(build=="26415486") Require(format=="ckf-distribution-v2" && Text(root,"game_version")=="2.7.113","26415486 requires its six-file image profile");
        if(build=="26509480") Require(format=="ckf-distribution-v2" && Text(root,"game_version")=="2.7.115","26509480 requires its six-file image profile");
        if(build=="26548517") Require(format=="ckf-distribution-v2" && Text(root,"game_version")=="2.7.117","26548517 requires its six-file image profile");
        if(build=="26624561") Require(format=="ckf-distribution-v2" && Text(root,"game_version")=="2.7.119","26624561 requires its six-file image profile");
        if(build=="26706259") Require(format=="ckf-distribution-v2" && Text(root,"game_version")=="2.7.121","26706259 requires its six-file image profile");
        if(build=="26775569") Require(format=="ckf-distribution-v2" && Text(root,"game_version")=="2.7.123","26775569 requires its six-file image profile");
        if(SharedImageLayout(build)) Require((format=="ckf-distribution-v2" || fileLore) && Text(root,"game_version")==(build=="27486358" ? "3.1.7" : build=="27308830" ? "3.0.27" : build=="27275743" ? "3.0.23" : build=="27212653" ? "3.0.21" : build=="27096291" ? "3.0.19" : build=="27018064" ? "3.0.17" : build=="26999301" ? "3.0.15" : "3.0.13"),build+" requires its image profile");
        if(build=="26839171") Require(format=="ckf-distribution-v2" && Text(root,"game_version")=="2.7.127","26839171 requires its six-file image profile");
        string[] paths;
        if(format=="ckf-distribution-v1") {
            paths=(string[])BasePaths.Clone();
            if(build=="25889011") paths[2]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/f3165aa803db5d6316c3952a1d313627.bundle";
            if(build=="25951469" || build=="25964281") paths[2]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/12a93a93a631419a4acec10bebefc84a.bundle";
        }
        else {
            Require(build=="25594089" || build=="25697586" || build=="25889011" || build=="25951469" || build=="25964281" || Relocated(build),"Unsupported image distribution build");
            string[] images=build=="25594089" ? LegacyImagePaths : CurrentImagePaths;
            paths=new string[6]; Array.Copy(BasePaths,paths,4); Array.Copy(images,0,paths,4,2);
            if(build=="25889011") paths[2]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/f3165aa803db5d6316c3952a1d313627.bundle";
            if(build=="25951469" || build=="25964281") paths[2]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/12a93a93a631419a4acec10bebefc84a.bundle";
            if(Relocated(build)) {
                paths[1]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/f1335b489121d5d0f88f37fff58849d9.bundle";
                paths[2]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/81abd4ea29932d9b79d378d018b7d98a.bundle";
                paths[3]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/b19430f3a52557e1df858dc46e1b0233.bundle";
                paths[4]=build=="26097464" ? "CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/53eac8afc5b57b0740ef08e062c1268b.bundle"
                                           : "CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/b495bc337d998091a40d0c5cebf7b587.bundle";
            }
        }
        if(build=="26198171") {
            paths[2]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/6f7da796053120e53bb28f13b9af03e7.bundle";
            paths[3]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/c8ff7ba58183d5beda8e7cdce8c2ebfa.bundle";
            paths[4]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/804228c7e0a40ff579ed96ad65e37333.bundle";
            paths[5]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/d31ee332273542d2e40d9d454e972012.bundle";
        }
        if(build=="26299178" || build=="26350623" || build=="26356887") {
            paths[2]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/0b9348cc08538730c3f67ad3b0747855.bundle";
            paths[3]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/c8ff7ba58183d5beda8e7cdce8c2ebfa.bundle";
            paths[4]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/804228c7e0a40ff579ed96ad65e37333.bundle";
            paths[5]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/d6e3f8f22e51d80390d490d497295666.bundle";
        }
        if(build=="26415486") {
            paths[2]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/0b9348cc08538730c3f67ad3b0747855.bundle";
            paths[3]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/825ea76e29ad6e0fcbcf4feb4c7f0a92.bundle";
            paths[4]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/804228c7e0a40ff579ed96ad65e37333.bundle";
            paths[5]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/d6e3f8f22e51d80390d490d497295666.bundle";
        }
        if(build=="26509480" || build=="26548517") {
            paths[2]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/0b9348cc08538730c3f67ad3b0747855.bundle";
            paths[3]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/825ea76e29ad6e0fcbcf4feb4c7f0a92.bundle";
            paths[4]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/e442ad58d7c153c49b63631ed3a6ddf1.bundle";
            paths[5]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/f212c027cdea45c9bad58f33abff9a4c.bundle";
        }
        if(build=="26624561") {
            paths[2]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/0b9348cc08538730c3f67ad3b0747855.bundle";
            paths[3]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/825ea76e29ad6e0fcbcf4feb4c7f0a92.bundle";
            paths[4]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/a7872d93df660a1d0aaeb7559323955f.bundle";
            paths[5]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/f212c027cdea45c9bad58f33abff9a4c.bundle";
        }
        if(build=="26706259") {
            paths[2]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/0b9348cc08538730c3f67ad3b0747855.bundle";
            paths[3]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/825ea76e29ad6e0fcbcf4feb4c7f0a92.bundle";
            paths[4]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/f27e111033fcac8ad8fc3c03489c3e24.bundle";
            paths[5]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/f212c027cdea45c9bad58f33abff9a4c.bundle";
        }
        if(build=="26775569") {
            paths[2]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/6a41c9e5e1f96795f762520715889f82.bundle";
            paths[3]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/825ea76e29ad6e0fcbcf4feb4c7f0a92.bundle";
            paths[4]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/f27e111033fcac8ad8fc3c03489c3e24.bundle";
            paths[5]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/f212c027cdea45c9bad58f33abff9a4c.bundle";
        }
        if(SharedImageLayout(build)) {
            bool caption2709 = build=="27096291" || build=="27212653" || build=="27275743" || build=="27308830" || build=="27486358";
            paths[2]=caption2709 ? "CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/e9e2f54c5055ef4617353a1d333f77f9.bundle"
                                 : "CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/6a41c9e5e1f96795f762520715889f82.bundle";
            paths[3]=caption2709 ? "CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/79ae11948adaf250802a6123922faa44.bundle"
                                 : "CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/3a276681132e7998b2e54989e3ec5ad7.bundle";
            paths[4]=build=="27486358" ? "CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/c7e1b2384c59836fec9e0e8510e447b3.bundle" : "CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/292d4914f3622b597eae0b26bba7a3c1.bundle";
            paths[5]=build=="27486358" ? "CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/107884c14b468181a46b29b6e9e34285.bundle" : (build=="27212653" || build=="27275743" || build=="27308830") ? "CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/8195f2f3e435edee6ee843686822a3b7.bundle"
                                                                                  : "CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/f212c027cdea45c9bad58f33abff9a4c.bundle";
        }
        if(build=="26839171") {
            paths[2]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/6a41c9e5e1f96795f762520715889f82.bundle";
            paths[3]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/825ea76e29ad6e0fcbcf4feb4c7f0a92.bundle";
            paths[4]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/f27e111033fcac8ad8fc3c03489c3e24.bundle";
            paths[5]="CyberKnights_Data/StreamingAssets/aa/StandaloneWindows64/f212c027cdea45c9bad58f33abff9a4c.bundle";
        }
        if(fileLore) {
            Array.Resize(ref paths,7);
            paths[6]="CyberKnights_Data/resources.assets";
        }
        var entries=root["files"] as object[]; Require(entries!=null && entries.Length==paths.Length,"Wrong file count");
        var result=new Manifest { Id=id,Files=new Row[paths.Length],Guards=new Dictionary<string,string>() };
        object imageStatus;
        if(root.TryGetValue("image_status",out imageStatus)) {
            var status=imageStatus as Dictionary<string,object>;
            Require((format=="ckf-distribution-v2" || fileLore) && (build=="25697586" || build=="25889011" || build=="25951469" || build=="25964281" || Relocated(build)) && status!=null,"Invalid partial image profile");
            Require(Text(status,"source_build")==build,"Partial image source build mismatch");
            Require(Text(status,"format")=="ckf-partial-image-summary-v1","Unsupported image status");
            foreach(string key in new [] {"complete","human_language_approval","full_game_qa"}) {
                object value; Require(status.TryGetValue(key,out value) && value is bool && !(bool)value,"Invalid partial approval: "+key);
            }
            var edited=status["edited_ids"] as object[];
            Require(edited!=null && edited.Length>0 && edited.Length<=32,"Invalid partial image count");
            if(build=="25889011" || build=="25951469" || build=="25964281" || Relocated(build)) {
                Require(Text(status,"evidence_source_build")=="25697586","Invalid reused image evidence build");
                var observed=status["ingame_observed_ids"] as object[];
                var notRun=status["ingame_not_run_ids"] as object[];
                Require(observed!=null && observed.Length==0 && notRun!=null && notRun.Length==edited.Length,"Old game QA cannot be reassigned");
            }
            long regions=Number(status,"rendered_regions"); Require(regions>0,"No partial image regions");
            if(Relocated(build)) {
                Require(regions==67,"Relocation region count mismatch");
                object available;
                Require(status.TryGetValue("historical_ingame_evidence_available",out available) && available is bool && !(bool)available,"Historical game evidence is unavailable");
                var evidence=status["evidence_sha256"] as Dictionary<string,object>;
                Require(evidence!=null && DigestField(evidence,"prior_archive")=="4833ae1876c9572100815df8045948eba80717182f4b894ba332fcbaad96983f","Wrong released image evidence anchor");
                foreach(string key in new [] {"relocation_stage_manifest","relocation_receipt","current_machine_report"}) DigestField(evidence,key);
                var expected=new HashSet<string>(RelocationIds,StringComparer.Ordinal);
                foreach(string key in new [] {"edited_ids","ingame_not_run_ids"}) Require(ImageIds(status,key,16).SetEquals(expected),"Invalid relocation evidence IDs");
                Require(ImageIds(status,"partial_ids",11).IsSubsetOf(expected),"Invalid partially edited IDs");
                Require(ImageIds(status,"held_ids",2).SetEquals(new [] {"ckf-image:10fa5342868340bff4037730a670069c2e6e4eef7bf090150f2780354c248e71","ckf-image:66a6e0d543860a4e38e193737acbf195c6f9c40864a667ff0f8166443364e0d6"}),"Invalid held image IDs");
                Require(ImageIds(status,"retained_ids",1).Contains("ckf-image:6a97d5c1701bdaff024f3ebb86bcacaa4f5c7a3c61b3255fea0407b3587c88e7"),"Invalid retained image ID");
                var all=new HashSet<string>(expected,StringComparer.Ordinal);
                all.UnionWith(ImageIds(status,"held_ids",2));
                all.UnionWith(ImageIds(status,"unrendered_ids",14));
                all.UnionWith(ImageIds(status,"retained_ids",1));
                Require(all.SetEquals(RelocationScopeIds),"Invalid historical image partition");
            }
            result.PartialImageNotice="PARTIAL images: "+edited.Length+" images / "+regions+" regions. English text remains; full image/game QA is incomplete.";
        }
        for(int i=0;i<paths.Length;i++) {
            var r=entries[i] as Dictionary<string,object>; Require(r!=null,"Invalid file row");
            Require(Text(r,"path")==paths[i] && Text(r,"payload")=="payload/"+i+".delta.gz","Unexpected target or payload");
            result.Files[i]=new Row {Path=paths[i],Before=DigestField(r,"before"),After=DigestField(r,"after"),
                Payload=Text(r,"payload"),PayloadHash=DigestField(r,"payload_sha256"),
                BeforeSize=Number(r,"before_size"),AfterSize=Number(r,"after_size"),PayloadSize=Number(r,"payload_size")};
        }
        var guards=root["guards"] as object[]; Require(guards!=null && guards.Length==2,"Expected two guards");
        foreach(object item in guards) {
            var r=item as Dictionary<string,object>; Require(r!=null,"Invalid guard");
            string rel=Text(r,"path"); Require(Array.IndexOf(Guards,rel)>=0 && !result.Guards.ContainsKey(rel),"Unknown/duplicate guard");
            result.Guards.Add(rel,DigestField(r,"sha256"));
        }
        if(build=="25889011") {
            Require(result.Guards[Guards[0]]=="3888d0e89a488073871af9b40d74eb79e1d07330e552acb5a11bc5208bb74a3a" &&
                    result.Guards[Guards[1]]=="e38e0251c570115feea465d356c3db1011a09e80e7d162480f1a4ab29a79b59b","Guard/build profile mismatch");
        }
        if(build=="25951469") {
            Require(result.Guards[Guards[0]]=="02752bed120a3cd3bb1757b02c11bee6a8754b2a812f4ef890c0fa389bd3befb" &&
                    result.Guards[Guards[1]]=="382d80b33027e0bc863302c92c79fa84c39c717e3bb17daf991fa2409a545efe","Guard/build profile mismatch");
        }
        if(build=="25964281") {
            Require(result.Guards[Guards[0]]=="96b480317ed77cbd43ca6dcb87a8099a1eba29840512c02f69f33f89f8a30912" &&
                    result.Guards[Guards[1]]=="4730c1ddb4fe809e5835dda6b5251a114736ae05180fd98aef883fea1cab62bd","Guard/build profile mismatch");
        }
        if(build=="26097464") {
            Require(result.Guards[Guards[0]]=="f9f37a09c8f7ac1057612c5c1682d6df9cf958e8bd5c757e637764bd7b9e5077" &&
                    result.Guards[Guards[1]]=="e45b4dd2c6cb0e760f994a58c3fa98fe49eb0474b136eb0ba8a7ab8a7b0b4d55","Guard/build profile mismatch");
            for(int i=0;i<paths.Length;i++) Require(result.Files[i].Before==Originals26097464[i],"Original target/build profile mismatch");
            Require(result.Files[1].After=="d23a95d170c98458973281a24c15b06b5e1065bdab6eda0d533880f2ee0730cc","Unverified 26097464 font result");
        }
        if(build=="26138768") {
            Require(result.Guards[Guards[0]]=="00c771cb9534cdfca3ce51acd98e6b1cf8a4ee75dcef6ee34c49bd27ed52de3a" &&
                    result.Guards[Guards[1]]=="56778d83a2fd108ebab4311a6639b9705750fb967705ff9a6852ef1c977f9d13","Guard/build profile mismatch");
            for(int i=0;i<paths.Length;i++) Require(result.Files[i].Before==Originals26138768[i],"Original target/build profile mismatch");
            Require(result.Files[1].After=="d23a95d170c98458973281a24c15b06b5e1065bdab6eda0d533880f2ee0730cc","Unverified 26138768 font result");
        }
        if(build=="26151125") {
            Require(result.Guards[Guards[0]]=="0538c1abc7a51cae89ebfba154c2f84067f28c66393c50c7db213bbc0e900caa" &&
                    result.Guards[Guards[1]]=="56778d83a2fd108ebab4311a6639b9705750fb967705ff9a6852ef1c977f9d13","Guard/build profile mismatch");
            for(int i=0;i<paths.Length;i++) Require(result.Files[i].Before==Originals26138768[i],"Original target/build profile mismatch");
            Require(result.Files[1].After=="d23a95d170c98458973281a24c15b06b5e1065bdab6eda0d533880f2ee0730cc","Unverified 26151125 font result");
        }
        if(build=="26198171") {
            Require(result.Guards[Guards[0]]=="8d14bf5d963269952c29b380c1eeb79b3896d167c165a600cbda7549dfb048b7" &&
                    result.Guards[Guards[1]]=="0e733e4dce50c564916044fd4b99c3d58647bf275a56d0c538282ad615846574","Guard/build profile mismatch");
            for(int i=0;i<paths.Length;i++) Require(result.Files[i].Before==Originals26198171[i],"Original target/build profile mismatch");
            Require(result.Files[1].After=="d23a95d170c98458973281a24c15b06b5e1065bdab6eda0d533880f2ee0730cc","Unverified 26198171 font result");
        }
        if(build=="26299178") {
            Require(result.Guards[Guards[0]]=="031ac1cd3aca09b11dda51afa025b0dda895c0054fe5b2a6b6bb2039b580961b" &&
                    result.Guards[Guards[1]]=="1719556a038aad1c186155d204202832ccf0fb84786706e4bca9a55f69e2ddfe","Guard/build profile mismatch");
            for(int i=0;i<paths.Length;i++) Require(result.Files[i].Before==Originals26299178[i],"Original target/build profile mismatch");
            Require(result.Files[1].After=="d23a95d170c98458973281a24c15b06b5e1065bdab6eda0d533880f2ee0730cc","Unverified 26299178 font result");
        }
        if(build=="26350623") {
            Require(result.Guards[Guards[0]]=="c8298cfce780151998cd31dd7c788f436f4f90b15c8fd122af42415aa40e2ef1" &&
                    result.Guards[Guards[1]]=="3f0e9d67e578f75345399fec3e82d3b2c1c1a4742b5e123ba8e23b8726164d55","Guard/build profile mismatch");
            for(int i=0;i<paths.Length;i++) Require(result.Files[i].Before==Originals26299178[i],"Original target/build profile mismatch");
            Require(result.Files[1].After=="d23a95d170c98458973281a24c15b06b5e1065bdab6eda0d533880f2ee0730cc","Unverified 26350623 font result");
        }
        if(build=="26356887") {
            Require(result.Guards[Guards[0]]=="03e792f90fffc8ac83fee9b12667da95ad4d1973e3fccea1f2acb53442d56a55" &&
                    result.Guards[Guards[1]]=="3f0e9d67e578f75345399fec3e82d3b2c1c1a4742b5e123ba8e23b8726164d55","Guard/build profile mismatch");
            Require(result.Files[0].Before=="3cae61afec22b6840ecb17a0b8d8395856e238c599303f23fd909e232e1f29c7","Original target/build profile mismatch");
            for(int i=1;i<paths.Length;i++) Require(result.Files[i].Before==Originals26299178[i],"Original target/build profile mismatch");
            Require(result.Files[1].After=="d23a95d170c98458973281a24c15b06b5e1065bdab6eda0d533880f2ee0730cc","Unverified 26356887 font result");
        }
        if(build=="26415486") {
            Require(result.Guards[Guards[0]]=="58be3ebbab06c6d8b77996e6353a0385bce9de85d6a403163f5418ee08c48906" &&
                    result.Guards[Guards[1]]=="322c58e1715f7396180217d6e233e1a9af9393dccba9507960cec1b2627233f5","Guard/build profile mismatch");
            Require(result.Files[0].Before=="711b0795aa0a689b43b35049b6ee7c02beb92ac311362e5f0625fa107a6f56e2","Original target/build profile mismatch");
            for(int i=1;i<paths.Length;i++) Require(result.Files[i].Before==(i==3 ? "e7975b201477b63e9f41252e1b3fe98fe34472f729521bb48c4435f5c0e8ecec" : Originals26299178[i]),"Original target/build profile mismatch");
            Require(result.Files[1].After=="d23a95d170c98458973281a24c15b06b5e1065bdab6eda0d533880f2ee0730cc","Unverified 26415486 font result");
        }
        if(build=="26509480" || build=="26548517") {
            Require(result.Guards[Guards[0]]=="f69480027c742bee63a88d48cc71f3f82233209ca37689fd9cf85c5145816aad" &&
                    result.Guards[Guards[1]]=="3339b56aaf92ce4a25bf2d5847c293f563a34267503d76e18c1865c6e132df58","Guard/build profile mismatch");
            Require(result.Files[0].Before=="c7acaec5273b32c49df604ff679e77b38347eae72b60b0d6b139be8f75f65177","Original target/build profile mismatch");
            for(int i=1;i<paths.Length;i++) Require(result.Files[i].Before==(i==3 ? "e7975b201477b63e9f41252e1b3fe98fe34472f729521bb48c4435f5c0e8ecec" : i==4 ? "f79be3fd637f6e95c0880799ee6f9c3dc5870c734063934189cd3168d64ad510" : i==5 ? "432bd433ce72ac78819cf6c421b9befd75df4ce6de2c76610df9de4881433e2d" : Originals26299178[i]),"Original target/build profile mismatch");
            Require(result.Files[1].After=="d23a95d170c98458973281a24c15b06b5e1065bdab6eda0d533880f2ee0730cc","Unverified 26509480 font result");
        }
        if(build=="26624561") {
            Require(result.Guards[Guards[0]]=="a909b6551ff68eb4a91dab00e6cacf25b7d4f122c24404429c9b3a6768228be0" &&
                    result.Guards[Guards[1]]=="6ec794e3327936dc012d819ddf3237556556e84c2fa8e48cb8027b1bd1253ba8","Guard/build profile mismatch");
            Require(result.Files[0].Before=="c7acaec5273b32c49df604ff679e77b38347eae72b60b0d6b139be8f75f65177","Original target/build profile mismatch");
            for(int i=1;i<paths.Length;i++) Require(result.Files[i].Before==(i==3 ? "e7975b201477b63e9f41252e1b3fe98fe34472f729521bb48c4435f5c0e8ecec" : i==4 ? "47f01b0494823fc857d0715c431cecbf2d73cfce176fa65e556446ef1c515d61" : i==5 ? "432bd433ce72ac78819cf6c421b9befd75df4ce6de2c76610df9de4881433e2d" : Originals26299178[i]),"Original target/build profile mismatch");
            Require(result.Files[1].After=="d23a95d170c98458973281a24c15b06b5e1065bdab6eda0d533880f2ee0730cc","Unverified 26624561 font result");
        }
        if(build=="26706259") {
            Require(result.Guards[Guards[0]]=="045f09b92183792c599f5a1f21c6cf3d29ce2a28f340b0ef5b6aefc29aaecc14" &&
                    result.Guards[Guards[1]]=="570b4d31099852f1fbd81886ff7926dbd1c776cdad42910e5d310b78578fafe8","Guard/build profile mismatch");
            Require(result.Files[0].Before=="74df5fb8abeb6696ba1c9f01aa94d695cdece656da6d38db528f67ea2d2ee90b","Original target/build profile mismatch");
            for(int i=1;i<paths.Length;i++) Require(result.Files[i].Before==(i==3 ? "e7975b201477b63e9f41252e1b3fe98fe34472f729521bb48c4435f5c0e8ecec" : i==4 ? "c4748f693846f2e7b9cea12aa6f707e497f466a7177c3824070a6f712b1e1a20" : i==5 ? "432bd433ce72ac78819cf6c421b9befd75df4ce6de2c76610df9de4881433e2d" : Originals26299178[i]),"Original target/build profile mismatch");
            Require(result.Files[1].After=="d23a95d170c98458973281a24c15b06b5e1065bdab6eda0d533880f2ee0730cc","Unverified 26706259 font result");
        }
        if(build=="26775569") {
            Require(result.Guards[Guards[0]]=="05f14df6bececaae7136a7183e444ca4dc7e3fa56d959656d043322fe6b99cd7" &&
                    result.Guards[Guards[1]]=="bd1e7ed12562714377d2d43eb953f908593c423c38b87f12fcbdf929594077d6","Guard/build profile mismatch");
            Require(result.Files[0].Before=="74df5fb8abeb6696ba1c9f01aa94d695cdece656da6d38db528f67ea2d2ee90b","Original target/build profile mismatch");
            for(int i=1;i<paths.Length;i++) Require(result.Files[i].Before==(i==2 ? "d86856784253510a521fd990bfb9020367145fb6a548008f9cacac618a870cc4" : i==3 ? "e7975b201477b63e9f41252e1b3fe98fe34472f729521bb48c4435f5c0e8ecec" : i==4 ? "c4748f693846f2e7b9cea12aa6f707e497f466a7177c3824070a6f712b1e1a20" : i==5 ? "432bd433ce72ac78819cf6c421b9befd75df4ce6de2c76610df9de4881433e2d" : Originals26299178[i]),"Original target/build profile mismatch");
            Require(result.Files[1].After=="d23a95d170c98458973281a24c15b06b5e1065bdab6eda0d533880f2ee0730cc","Unverified 26775569 font result");
        }
        if(SharedImageLayout(build)) {
            bool caption2709 = build=="27096291" || build=="27212653" || build=="27275743" || build=="27308830" || build=="27486358";
            Require(result.Guards[Guards[0]]==(build=="27486358" ? "e58b10de9b5e78d307221cedf3a316469c2af48c387d98707effa85dfc977dc5" : build=="27308830" ? "a36f924bc5cf20a566726e6ae9a2e8a8192688f6b96a8a18889c52ca0e3cbd44" : build=="27275743" ? "0a2bc918c8d5ea1aed79438efe4b2ce01b257366b4981f1a93a0a39e97b39744" : build=="27212653" ? "a2dea6922db01ec25661fad8e5df0af1e0479605198b7de185223a53aff504c2" : build=="27096291" ? "6bcdd7fa0729d3dc5c7e6480c01b141141aa15d059d543280d5ba5a133dfa2b8" : build=="27018064" ? "b6694835dd9522665d739b0784ba8b996bf13ef17586c373811de2fbd1ddc4e8" : build=="26999301" ? "63afa4c35d897a004cd53efe0569f8d64f7ee346fe4cd0ab78c5bdfd71d59173" : "6ee76a7253aa4279927c95eb410bcb2c86d0e974c624cc0a06abb38acdbc28ac") &&
                    result.Guards[Guards[1]]==(build=="27486358" ? "ae3acb78cfd7135d6c9f986f17a189bf2549209fe339577224dcd18df201e4eb" : build=="27308830" ? "758bb974e4cb62322dc9aa645fe54eeb8dc039c50b1ba4ed79aa0a8405d76ce2" : build=="27275743" ? "e1af4d7c75ef1304dc922877c60cb3666c84cd3cd2209ab0d388359fea346815" : build=="27212653" ? "6675a62c471a08c1d6fd4ab97ca0eac606b1eb3564ff81f061e239d2e5eddc95" : build=="27096291" ? "e775d3e0f261dca86a519a737d3659e5b421041d5c083d07b7f58411b575fb6f" : build=="27018064" ? "f2eebabeaf8a7fa6f7f85a05551b55dfb525db6d6f18583ac9aafa7a9fb758a7" : "aef940285ad474f85b117fdc46650f98328a2b4ac4ee225bc76c37b634583880"),"Guard/build profile mismatch");
            Require(result.Files[0].Before==(build=="27486358" ? "69131e4c1a6f34ac52869f0850ad3b011deecea1edda8340b0714cf082b69695" : (build=="27308830" || build=="27275743") ? "9a6f580e20f63c3a73f82145fc79edf05d02b1521e008633894e1e724e6e595f" : build=="27212653" ? "17919973604884db6f66b25a3d9681f918806e44a815bb83282751a8f68831ce" : build=="27096291" ? "b370b670ae3179848df2f6185973d1fbca9024fcbc2fbb1a03e6a0c3314c331f" : build=="27018064" ? "eb79a37fddc3789f4c175810999595c0a3a775334638611b77217a3ae108c64d" : "e3369e756814ff4430d9ba960ec0aec69b43c60580e14831a7f8e49b15a5e06b"),"Original target/build profile mismatch");
            for(int i=1;i<6;i++) Require(result.Files[i].Before==(i==2 ? (caption2709 ? "d85dde83fcc8b6182207a206efc4ec1232ae5a64fd168f131e73ec31449b70f8" : "d86856784253510a521fd990bfb9020367145fb6a548008f9cacac618a870cc4") : i==3 ? (caption2709 ? "53e4196f5a260755e9800084847747dff4481b759128ea1274d13e118e299170" : "9a7d10c2c88c0255eaad23b36ea276b55bdfb21cb232a31f4389dc144f111004") : i==4 && build=="27486358" ? "910bda4ac62d67d27bbbd391cc902736a78146a9840a33a62c5d44fcda4ec2f7" : i==4 ? "cc5b249952ac59a660a2088c578b860ff7ae1c5f20bd6f34eeef401da5b4cfaf" : i==5 && build=="27486358" ? "aa32ce9f76af7977595651e0bc649d5c54c783b26a513176150c2575fd82b533" : i==5 ? ((build=="27212653" || build=="27275743" || build=="27308830") ? "7513947b29ffa893feba30be453c58c37cc2bb21abf63a9ddcf18693a11d2676" : "432bd433ce72ac78819cf6c421b9befd75df4ce6de2c76610df9de4881433e2d") : Originals26299178[i]),"Original target/build profile mismatch");
            Require(result.Files[1].After=="d23a95d170c98458973281a24c15b06b5e1065bdab6eda0d533880f2ee0730cc","Unverified "+build+" font result");
            if(fileLore) Require(result.Files[6].Before==(build=="27486358" ? "9b357eaddd39aae474f76652b78b2c0bcb6077fe60d28bae32abefced30a746d" : build=="27308830" ? "672365b3e77643842c279ae4a09b8b5a032bb2b3e47deccfe0146a0c2c640756" : build=="27275743" ? "6ad6e32266784f46e7af420d382f94e4f34c07afab14c4bed8b86b0bdba295ce" : build=="27212653" ? "3f7988c3cb944ccadb762ca32976981217d7a82c983eb308c0107b465bbdbe9c" : build=="27096291" ? "933d7b9ca859b5ebd865f53edffdb5940c935ab5359666c9721f726f51ab557c" : build=="27018064" ? "53d2e5b9842b4522a26dd6fa2b1fee9442aca58572849e9c5b2a78c848b1a5ce" : build=="26999301" ? "c6dc4011f7a720d3fab99df189311754543bbeb2d40cb8f2e53bd59944d092bb" : "bfd6ccadd2def1cf2c6e3c087cfcb26de4647674ab1f13a0b3163510ae45bbad"),"Original resources asset profile mismatch");
        }
        if(build=="26839171") {
            Require(result.Guards[Guards[0]]=="1b132b2899016d336efc38a8904fedcd7937f7c712ac9585544acd5830201a05" &&
                    result.Guards[Guards[1]]=="fdd051e74bf2ba1455085ba0b1107509d8c8f1012af19d47263c5f4c1caf2f80","Guard/build profile mismatch");
            Require(result.Files[0].Before=="74df5fb8abeb6696ba1c9f01aa94d695cdece656da6d38db528f67ea2d2ee90b","Original target/build profile mismatch");
            for(int i=1;i<paths.Length;i++) Require(result.Files[i].Before==(i==2 ? "d86856784253510a521fd990bfb9020367145fb6a548008f9cacac618a870cc4" : i==3 ? "e7975b201477b63e9f41252e1b3fe98fe34472f729521bb48c4435f5c0e8ecec" : i==4 ? "c4748f693846f2e7b9cea12aa6f707e497f466a7177c3824070a6f712b1e1a20" : i==5 ? "432bd433ce72ac78819cf6c421b9befd75df4ce6de2c76610df9de4881433e2d" : Originals26299178[i]),"Original target/build profile mismatch");
            Require(result.Files[1].After=="d23a95d170c98458973281a24c15b06b5e1065bdab6eda0d533880f2ee0730cc","Unverified 26839171 font result");
        }
        if(format=="ckf-distribution-v2" && (build=="25889011" || build=="25951469" || build=="25964281" || Relocated(build))) Require(result.PartialImageNotice!=null,build+" images require partial status");
        if(format=="ckf-distribution-v2" && build!="25889011" && build!="25951469" && build!="25964281" && !Relocated(build)) {
            string english=build=="25594089" ? "6a0de0621ab04c4865cabcab5b3058ae854261f7952a0b3f0a44c1ec9c704c6a" : "dc181972ed1c734fdd703e7077af492972d9bdd9af212d8dbc8a2800c448e2d8";
            string catalog=build=="25594089" ? "08778902ee99fc8714d0c4752349075d002720a00162c9dad186c12d9f327133" : "48bb9cca0500656eede32b28a366e82f10a5cee54e3a02686a1e15234910954a";
            Require(result.Guards.Count==2 && result.Guards[Guards[0]]==english && result.Guards[Guards[1]]==catalog,"Guard/build profile mismatch");
        }
        return result;
    }
    static void Safe(string path) {
        string p=System.IO.Path.GetFullPath(path);
        while(!String.IsNullOrEmpty(p)) {
            try { Require((File.GetAttributes(p)&FileAttributes.ReparsePoint)==0,"Linked paths are not supported: "+p); }
            catch(FileNotFoundException) {} catch(DirectoryNotFoundException) {}
            string next=System.IO.Path.GetDirectoryName(p); if(next==p) break; p=next;
        }
        if(File.Exists(path)) {
            using(var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read)) {
                FileInfo info; Require(GetFileInformationByHandle(stream.SafeFileHandle,out info),"Cannot inspect file links");
                Require(info.Links==1,"Hardlinked files are not supported: "+path);
            }
        }
    }
    static string At(string root,string relative) {
        string p=System.IO.Path.GetFullPath(System.IO.Path.Combine(root,relative.Replace('/',System.IO.Path.DirectorySeparatorChar)));
        Require(p.StartsWith(root.TrimEnd('\\','/')+System.IO.Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase),"Path escapes root");
        Safe(p); return p;
    }
    static string Hash(string path) {
        Safe(path);
        using(var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read,1048576)) using(var sha=SHA256.Create())
            return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-","").ToLowerInvariant();
    }
    static void Check(string path,string expected) { Require(Hash(path)==expected,"Hash mismatch; no overwrite: "+path); }
    static void Idle() { Require(Process.GetProcessesByName("CyberKnights").Length==0,"Close CyberKnights before patching."); }
    static void CheckGuards(string game,Manifest m) { foreach(var pair in m.Guards) Check(At(game,pair.Key),pair.Value); }
    static bool IsTransientReplaceError(IOException e) {
        int hr = Marshal.GetHRForException(e);
        if((hr & ~0xFFFF) != unchecked((int)0x80070000)) return false;
        int code = hr & 0xFFFF;
        return code == 32 || code == 33 || code == 1175;
    }
    static void ReplaceFileTransient(string source,string target,string displaced,bool checkIdle) {
        for(int attempt=1;;attempt++) {
            if(checkIdle) Idle();
            try { File.Replace(source,target,displaced); return; }
            catch(IOException e) {
                if(attempt>=10 || !IsTransientReplaceError(e) || !File.Exists(source) || (displaced!=null && File.Exists(displaced))) throw;
                System.Threading.Thread.Sleep(50*attempt);
            }
        }
    }
    static void AtomicText(string path,string value) {
        Safe(path); string temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
        try { File.WriteAllText(temp,value,new UTF8Encoding(false));
            if(File.Exists(path)) ReplaceFileTransient(temp,path,null,false); else File.Move(temp,path);
        } finally { if(File.Exists(temp)) File.Delete(temp); }
    }
    static void CopyNew(string source,string destination,string expected) {
        Safe(destination);
        if(File.Exists(destination)) { Check(destination,expected); return; }
        string temp=destination+"."+Guid.NewGuid().ToString("N")+".tmp";
        try { File.Copy(source,temp,false); Check(temp,expected); File.Move(temp,destination); }
        finally { if(File.Exists(temp)) File.Delete(temp); }
    }
    static byte[] Exact(BinaryReader r,int count) {
        byte[] bytes=r.ReadBytes(count); Require(bytes.Length==count,"Truncated delta"); return bytes;
    }
    static void Decode(string original,string delta,string output,long size) {
        Require(size>=0 && size<=Limit,"Output too large");
        Require(new System.IO.FileInfo(original).Length<=Limit,"Original too large");
        // COPY offsets are nonsequential. Buffer once rather than issuing thousands
        // of tiny disk/network seeks (especially on a WSL/UNC-backed game folder).
        using(var source=new MemoryStream(File.ReadAllBytes(original),false))
        using(var input=new FileStream(delta,FileMode.Open,FileAccess.Read,FileShare.Read,1048576))
        using(var zip=new GZipStream(input,CompressionMode.Decompress)) using(var r=new BinaryReader(zip))
        using(var target=new FileStream(output,FileMode.CreateNew,FileAccess.Write,FileShare.None,65536)) {
            Require(Encoding.ASCII.GetString(Exact(r,8))=="CKFDLT1\0" && r.ReadUInt64()==(ulong)size,"Invalid delta header");
            byte[] buffer=new byte[65536]; long written=0;
            while(true) {
                int op=r.ReadByte(); if(op==0) { Require(written==size && zip.ReadByte()==-1,"Invalid delta end"); break; }
                Require(op==1 || op==2,"Unknown delta opcode");
                ulong offset=op==1 ? r.ReadUInt64() : 0; uint length=r.ReadUInt32();
                Require(length>0 && length<=size-written,"Delta overflow");
                if(op==1) {
                    Require(offset<=(ulong)source.Length && length<=(ulong)source.Length-offset,"Copy outside source");
                    source.Position=(long)offset;
                }
                long left=length;
                while(left>0) {
                    int count=(int)Math.Min(left,buffer.Length);
                    int got=op==1 ? source.Read(buffer,0,count) : zip.Read(buffer,0,count);
                    Require(got>0,"Truncated delta data"); target.Write(buffer,0,got); left-=got;
                }
                written+=length;
            }
            target.Flush(true);
        }
    }
    static void BackupChecks(string backup,Manifest m,string manifestHash) {
        Check(At(backup,"manifest.json"),manifestHash);
        for(int i=0;i<m.Files.Length;i++) Check(At(backup,i+".original"),m.Files[i].Before);
    }
    static void KnownTargets(string game,Manifest m) {
        foreach(Row r in m.Files) {
            string hash=Hash(At(game,r.Path)); Require(hash==r.Before || hash==r.After,"External change detected; keep files and backup: "+r.Path);
        }
    }
    static void ReplaceChecked(string source,string target,string backup,string before,string after) {
        Idle(); Check(target,before);
        string displaced=At(backup,"displaced-"+Guid.NewGuid().ToString("N")+".bin");
        ReplaceFileTransient(source,target,displaced,true);
        if(Hash(displaced)!=before || Hash(target)!=after) {
            AtomicText(At(backup,"state.txt"),"CONFLICT");
            throw new Conflict("Concurrent file change. No automatic overwrite. Preserved file: "+displaced);
        }
        File.Delete(displaced);
    }
    static void CleanWork(string backup,Manifest m) {
        // Validate every work directory before deleting anything. Keep all displaced evidence.
        var dirs=Directory.GetDirectories(backup,"work-*");
        foreach(string dir in dirs) {
            Safe(dir);
            Require(Regex.IsMatch(System.IO.Path.GetFileName(dir),"\\Awork-[0-9a-f]{32}\\z"),"Unknown work directory");
            Require(Directory.GetDirectories(dir).Length==0,"Nested work directory");
            foreach(string p in Directory.GetFiles(dir)) {
                Safe(p); string name=System.IO.Path.GetFileName(p);
                bool allowed=false;
                for(int i=0;i<m.Files.Length;i++) if(name==i+".patched") allowed=true;
                Require(allowed,"Unknown file in work directory");
            }
        }
        foreach(string dir in dirs) {
            foreach(string p in Directory.GetFiles(dir)) File.Delete(p);
            Directory.Delete(dir,false);
        }
    }
    static void Restore(string game,string backup,Manifest m,string manifestHash) {
        CheckGuards(game,m); BackupChecks(backup,m,manifestHash); KnownTargets(game,m); Idle();
        Require(!File.Exists(At(backup,"state.txt")) || File.ReadAllText(At(backup,"state.txt"))!="CONFLICT","Concurrent-change evidence requires manual recovery; backup retained");
        AtomicText(At(backup,"state.txt"),"RESTORING");
        for(int i=0;i<m.Files.Length;i++) {
            Row r=m.Files[i]; string target=At(game,r.Path);
            if(Hash(target)==r.Before) continue;
            string temp=At(backup,"restore-"+Guid.NewGuid().ToString("N")+".tmp");
            try { File.Copy(At(backup,i+".original"),temp,false); Check(temp,r.Before);
                ReplaceChecked(temp,target,backup,r.After,r.Before);
            } finally { if(File.Exists(temp)) File.Delete(temp); }
        }
        foreach(Row r in m.Files) Check(At(game,r.Path),r.Before);
        AtomicText(At(backup,"state.txt"),"RESTORED");
        CleanWork(backup,m);
    }
    public static int Run(string package,string mode,bool unattended) {
        try {
            Require(mode=="install" || mode=="uninstall" || mode=="verify","Invalid mode");
            package=System.IO.Path.GetFullPath(package).TrimEnd('\\','/'); Safe(package);
            Require(System.IO.Path.GetFileName(package)=="cyberknights-ko","Extract as GAME\\cyberknights-ko\\install.cmd");
            string game=Directory.GetParent(package).FullName; Safe(game);
            Require(!game.StartsWith("\\\\",StringComparison.Ordinal) &&
                new DriveInfo(System.IO.Path.GetPathRoot(game)).DriveFormat=="NTFS",
                "Extract into the game's local NTFS drive. Network/WSL UNC folders are not supported.");
            Require(File.Exists(At(game,"CyberKnights.exe")) && Directory.Exists(At(game,"CyberKnights_Data")),"Parent is not the CyberKnights game folder.");
            string manifestPath=At(package,"manifest.json"); Manifest m=ReadManifest(manifestPath); string manifestHash=Hash(manifestPath);
            Idle(); CheckGuards(game,m);
            foreach(Row r in m.Files) {
                Require(File.Exists(At(game,r.Path)),"Missing game file: "+r.Path);
                if(mode!="uninstall") {
                    string p=At(package,r.Payload); Require(new System.IO.FileInfo(p).Length==r.PayloadSize,"Payload size mismatch"); Check(p,r.PayloadHash);
                }
            }
            KnownTargets(game,m);
            if(m.PartialImageNotice!=null) Console.WriteLine(m.PartialImageNotice);
            if(mode=="verify") {
                foreach(Row r in m.Files) Check(At(game,r.Path),r.After);
                Console.WriteLine("Verified Korean patch: "+m.Id); return 0;
            }
            Console.WriteLine("Target: "+game); Console.WriteLine("Patch: "+m.Id+" / "+mode);
            if(!unattended) { Console.Write("Continue? [y/N] "); if(!String.Equals(Console.ReadLine(),"y",StringComparison.OrdinalIgnoreCase)) return 2; }
            string lockPath=At(game,".cyberknights-ko.lock");
            using(var held=new FileStream(lockPath,FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None))
            using(var guards=new GuardLock(game,m)) {
                Idle(); CheckGuards(game,m); KnownTargets(game,m);
                string backup=At(game,".cyberknights-ko-backup/"+m.Id);
                Console.WriteLine("Backup: "+backup);
                if(mode=="uninstall") { Restore(game,backup,m,manifestHash); Console.WriteLine("Original files restored. Backup retained."); return 0; }
                string state=At(backup,"state.txt");
                bool ready=File.Exists(state);
                if(ready) {
                    Require(new[]{"PREPARED","APPLIED","RESTORED","RESTORING"}.ContainsValue(File.ReadAllText(state)),"Unknown/conflict backup state; preserve backup and request recovery");
                    BackupChecks(backup,m,manifestHash);
                } else {
                    foreach(Row r in m.Files) Check(At(game,r.Path),r.Before);
                    Directory.CreateDirectory(backup); Safe(backup);
                    CopyNew(manifestPath,At(backup,"manifest.json"),manifestHash);
                    for(int i=0;i<m.Files.Length;i++) CopyNew(At(game,m.Files[i].Path),At(backup,i+".original"),m.Files[i].Before);
                    BackupChecks(backup,m,manifestHash); AtomicText(state,"PREPARED");
                }
                CleanWork(backup,m);
                bool already=true; foreach(Row r in m.Files) if(Hash(At(game,r.Path))!=r.After) already=false;
                if(already) { AtomicText(state,"APPLIED"); Console.WriteLine("Already installed; verified."); return 0; }
                string work=At(backup,"work-"+Guid.NewGuid().ToString("N")); Directory.CreateDirectory(work);
                // Materialize and hash every output before the first game file changes.
                for(int i=0;i<m.Files.Length;i++) {
                    Row r=m.Files[i]; string payload=At(package,r.Payload); Check(payload,r.PayloadHash);
                    Decode(At(backup,i+".original"),payload,At(work,i+".patched"),r.AfterSize); Check(At(work,i+".patched"),r.After);
                }
                BackupChecks(backup,m,manifestHash); CheckGuards(game,m); KnownTargets(game,m); Idle();
                AtomicText(state,"PREPARED");
                try {
                    for(int i=0;i<m.Files.Length;i++) {
                        Row r=m.Files[i]; string target=At(game,r.Path); string current=Hash(target);
                        Require(current==r.Before || current==r.After,"Concurrent change detected");
                        if(current!=r.After) ReplaceChecked(At(work,i+".patched"),target,backup,r.Before,r.After);
                    }
                    foreach(Row r in m.Files) Check(At(game,r.Path),r.After);
                    AtomicText(state,"APPLIED");
                } catch(Conflict) { throw;
                } catch {
                    Console.WriteLine("Install interrupted. Attempting guarded restore.");
                    Restore(game,backup,m,manifestHash); throw;
                }
                CleanWork(backup,m);
                Console.WriteLine("Korean patch installed. Select Korean in the game language menu.");
                Console.WriteLine("Existing saved character names are not renamed."); return 0;
            }
        } catch(Exception e) { Console.Error.WriteLine("Patch stopped: "+e.Message); return 1; }
    }
    static bool ContainsValue(this string[] values,string value) { return Array.IndexOf(values,value)>=0; }
}
