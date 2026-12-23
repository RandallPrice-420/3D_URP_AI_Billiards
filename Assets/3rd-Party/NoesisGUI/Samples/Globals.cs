using UnityEngine;


namespace Noesis
{
    public static class Globals
    {
        private static string placeHolderFile   = "[FILE]";
        private static string placeHolderFolder = "[FOLDER]";



        public static string GetResourcesFolder(string folder = "", string file = "")
        {
            string path = $"Assets/3rd-Party/NoesisGUI/Samples/{placeHolderFolder}/{placeHolderFile}"
                           .Replace(placeHolderFolder, folder)
                           .Replace(placeHolderFile,   file);

            return path;

        }   // GetResourcesFolder()



    }   // class Globals

}   // namespace Noesis
