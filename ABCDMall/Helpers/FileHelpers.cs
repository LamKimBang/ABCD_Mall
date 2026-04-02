namespace ABCDMall.Helpers
{
    public class FileHelpers
    {
        public static string genereteFileName(string fileName)
        {
            //a.doc.txt.png.gif => adasfdgfggfgsdfafafafdssfdss.gif
            var name = Guid.NewGuid().ToString().Replace("-", "");
            var lastIndex = fileName.LastIndexOf('.');
            var ext = fileName.Substring(lastIndex);
            return name + ext;
        }
    }
}
