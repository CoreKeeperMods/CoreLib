using I2.Loc;
using UnityEditor;

namespace CoreLib.Editor
{
    public class LocalizationTool
    {
        [MenuItem("Window/Core Keeper Tools/Init localization")]
        public static void EnablePugPreview()
        {
            var sources =  LocalizationManager.Sources;
            
            while (sources.Count <= 1)
            {
                var source = new LanguageSourceData();
                sources.Add(source);
            }
            
            I2TextDataBlockImporter.InitializeI2();
        }
    }
}