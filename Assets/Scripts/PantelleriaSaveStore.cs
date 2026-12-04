using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Ironclads
{
    public sealed class PantelleriaSaveStore
    {
        public string DirectoryPath {get;}
        public PantelleriaSaveStore(string directory=null)
        {
            DirectoryPath=Path.GetFullPath(directory??Path.Combine(Application.persistentDataPath,"PantelleriaSaves"));
        }
        public static string ValidateName(string name)
        {
            name=(name??"").Trim();
            if(name.Length==0||name.Length>64)throw new ArgumentException("Use a save name between 1 and 64 characters.");
            if(name.Any(c=>!char.IsLetterOrDigit(c)&&" -_()'".IndexOf(c)<0))throw new ArgumentException("Save names may contain letters, numbers, spaces, hyphens, underscores, apostrophes and parentheses.");
            if(Regex.IsMatch(name,@"^(CON|PRN|AUX|NUL|COM[1-9¹²³]|LPT[1-9¹²³])$",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant))throw new ArgumentException("That name is reserved by Windows; choose another save name.");
            return name;
        }
        public string PathFor(string name)=>Path.Combine(DirectoryPath,ValidateName(name)+".json");
        public string[] Names()
        {
            if(!Directory.Exists(DirectoryPath))return Array.Empty<string>();
            return Directory.GetFiles(DirectoryPath,"*.json").OrderByDescending(File.GetLastWriteTimeUtc)
                .ThenBy(Path.GetFileNameWithoutExtension,StringComparer.OrdinalIgnoreCase).Select(Path.GetFileNameWithoutExtension).ToArray();
        }
        public void Save(Scenario state,string name)
        {
            string path=PathFor(name);
            if(state==null||!state.Pantelleria)throw new ArgumentException("Named fleet saves require a Pantelleria table.");
            string json=JsonUtility.ToJson(state,true);Scenario.Parse(json);
            Directory.CreateDirectory(DirectoryPath);
            string temporary=path+".tmp-"+Guid.NewGuid().ToString("N");
            try
            {
                File.WriteAllText(temporary,json,new UTF8Encoding(false));
                if(File.Exists(path))File.Replace(temporary,path,path+".bak");
                else File.Move(temporary,path);
            }
            finally {if(File.Exists(temporary))File.Delete(temporary);}
        }
        public Scenario Load(string name)
        {
            var loaded=Scenario.Parse(File.ReadAllText(PathFor(name)));
            if(!loaded.Pantelleria)throw new InvalidDataException("This file is not a Pantelleria saved game.");
            return loaded;
        }
        public string LatestPath(string quickSavePath=null)
        {
            var named=Directory.Exists(DirectoryPath)?Directory.GetFiles(DirectoryPath,"*.json"):Array.Empty<string>();
            string quick=quickSavePath??Path.Combine(Application.persistentDataPath,"pantelleria-1901.json");
            return named.Concat(File.Exists(quick)?new[]{quick}:Array.Empty<string>()).OrderByDescending(File.GetLastWriteTimeUtc)
                .ThenBy(p=>p,StringComparer.OrdinalIgnoreCase).FirstOrDefault();
        }
        public Scenario LoadLatest(out string path,string quickSavePath=null)
        {
            path=LatestPath(quickSavePath);if(path==null)return null;
            var loaded=Scenario.Parse(File.ReadAllText(path));
            if(!loaded.Pantelleria)throw new InvalidDataException("The most recent save is not a Pantelleria game.");
            return loaded;
        }
    }
}
