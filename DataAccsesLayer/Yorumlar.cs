using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccsesLayer
{
    public class Yorumlar
    {
        public int ID { get; set; }
        public int KullaniciID { get; set; }
        public string KullaniciStr { get; set; }
        public int ParcaID { get; set; }
        public string ParcaStr { get; set; }
        public string Içerik { get; set; }
        public bool Durum {  get; set; }
        public string Durumstr {  get; set; }

    }
}
