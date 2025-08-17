using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DataAccsesLayer
{
    public class DataModel
    {
        SqlConnection con; SqlCommand cmd;
        public DataModel()
        {
            con = new SqlConnection(ConnetionStrings.constr);
            cmd = con.CreateCommand();
        }
        #region kullanıcı işlemleri
        public List<Kullanicilar> KullaniciListele()
        {
            try
            {
                List<Kullanicilar> kullanicilar = new List<Kullanicilar>();
                cmd.CommandText = "SELECT k.ID,k.Isim,k.Soyisim,k.KullaniciAdi,k.Sifre,k.KullaniciTurID,kt.Isim,k.Durum FROM Kullanicilar AS k JOIN KullaniciTur AS kt ON kt.ID=k.KullaniciTurID ";
                cmd.Parameters.Clear();
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Kullanicilar kul = new Kullanicilar();
                    kul.ID = reader.GetInt32(0);
                    kul.Isim = reader.GetString(1);
                    kul.Soyisim = reader.GetString(2);
                    kul.KullaniciAdi = reader.GetString(3);
                    kul.Sifre = reader.GetString(4);
                    kul.KullaniciTurID = reader.GetInt32(5);
                    kul.KullaniciTurSTR = reader.GetString(6);
                    kul.Durum = reader.GetBoolean(7);
                    kul.DurumStr = reader.GetBoolean(7) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label";
                    kullanicilar.Add(kul);
                }
                return kullanicilar;
            }
            catch
            {

                return null;
            }
            finally { con.Close(); }
        }
        public Kullanicilar KullanıcıGetir(int ID)
        {
            try
            {
                cmd.CommandText = "SELECT k.ID,k.Isim,k.Soyisim,k.KullaniciAdi,k.Sifre,k.KullaniciTurID,kt.Isim,k.Durum FROM Kullanicilar AS k JOIN KullaniciTur AS kt ON kt.ID=k.KullaniciTurID WHERE k.ID=@ID";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@ID", ID);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                Kullanicilar kul = new Kullanicilar();
                while (reader.Read())
                {
                    kul.ID = reader.GetInt32(0);
                    kul.Isim = reader.GetString(1);
                    kul.Soyisim = reader.GetString(2);
                    kul.KullaniciAdi = reader.GetString(3);
                    kul.Sifre = reader.GetString(4);
                    kul.KullaniciTurID = reader.GetInt32(5);
                    kul.KullaniciTurSTR = reader.GetString(6);
                    kul.Durum = reader.GetBoolean(7);
                    kul.DurumStr = reader.GetBoolean(7) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label";

                }
                return kul;
            }
            catch
            {

                return null;
            }
            finally { con.Close(); }

        }
        public bool KullaniciDurumDegıs(int ID)
        {
            try
            {
                Kullanicilar kul = KullanıcıGetir(ID);
                if (kul.Durum)
                {
                    cmd.CommandText = "UPDATE Kullanicilar  SET Durum=0 WHERE ID=@ID";
                }
                else
                {
                    cmd.CommandText = "UPDATE Kullanicilar  SET Durum=0 WHERE ID=@ID";
                }
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@ID", ID);
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {

                return false;
            }
            finally { con.Close(); }
        }
        public bool KullaniciEkle(Kullanicilar kul)
        {
            try
            {
                cmd.CommandText = "INSERT INTO Kullanicilar (Isim,Soyisim,KullaniciAdi,Sifre,Durum,KullaniciTurID) VALUES (@Isim,@Soyisim,@KullaniciAdi,@Sifre,@Durum,@KullaniciTurID)";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@Isim", kul.Isim);
                cmd.Parameters.AddWithValue("@Soyisim", kul.Soyisim);
                cmd.Parameters.AddWithValue("@KullaniciAdi", kul.KullaniciAdi);
                cmd.Parameters.AddWithValue("@Sifre", kul.Sifre);
                cmd.Parameters.AddWithValue("@Durum", kul.Durum);
                cmd.Parameters.AddWithValue("@KullaniciTurID", kul.KullaniciTurID);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally { con.Close(); }
        }
        public bool KullaniciDuzenle(Kullanicilar kul)
        {
            try
            {
                cmd.CommandText = "INSERT INTO Kullanicilar (Isim,Soyisim,KullaniciAdi,Sifre,Durum,KullaniciTurID) VALUES (@Isim,@Soyisim,@KullaniciAdi,@Sifre,@Durum,@KullaniciTurID) WHERE ID=@ID";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@Isim", kul.Isim);
                cmd.Parameters.AddWithValue("@Soyisim", kul.Soyisim);
                cmd.Parameters.AddWithValue("@KullaniciAdi", kul.KullaniciAdi);
                cmd.Parameters.AddWithValue("@Sifre", kul.Sifre);
                cmd.Parameters.AddWithValue("@Durum", kul.Durum);
                cmd.Parameters.AddWithValue("@KullaniciTurID", kul.KullaniciTurID);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;


            }
            catch
            {

                return false;
            }
            finally { con.Close(); }
        }
        #endregion

        #region Kategori Işlemleri
        public List<Kategoriler> KategoriListele()
        {
            try
            {
                List<Kategoriler> Kategoriler = new List<Kategoriler>();
                cmd.CommandText = "SELECT * FROM Kategoriler";
                cmd.Parameters.Clear();
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Kategoriler k = new Kategoriler();
                    k.ID = reader.GetInt32(0);
                    k.Isim = reader.GetString(1);
                    k.Foto = reader.GetString(2);
                    k.Durum = reader.GetBoolean(3);
                    k.Durumstr = reader.GetBoolean(3) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label";
                    Kategoriler.Add(k);
                }
                return Kategoriler;
            }
            catch
            {

                return null;
            }
            finally { con.Close(); }
        }
        public List<Kategoriler> AktifKategoriListele()
        {
            try
            {
                List<Kategoriler> kategoriler = new List<Kategoriler>();
                cmd.CommandText = "SELECT*FROM Kategoriler WHERE Durum=1";
                cmd.Parameters.Clear();
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Kategoriler k = new Kategoriler();
                    k.ID = reader.GetInt32(0);
                    k.Isim = reader.GetString(1);
                    k.Foto = reader.GetString(2);
                    k.Durum = reader.GetBoolean(3);
                    k.Durumstr = reader.GetBoolean(3) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label";
                    kategoriler.Add(k);
                }
                return kategoriler;
            }
            catch
            {

                return null;
            }
            finally { con.Close(); }
        }
        public List<Kategoriler> KategoriListele(bool Durum)
        {
            try
            {
                List<Kategoriler> Kategoriler = new List<Kategoriler>();
                cmd.CommandText = "SELECT * FROM Kategoriler WHERE Durum=@Durum";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@Durum", Durum);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Kategoriler k = new Kategoriler();
                    k.ID = reader.GetInt32(0);
                    k.Isim = reader.GetString(1);
                    k.Foto = reader.GetString(2);
                    k.Durum = reader.GetBoolean(3);
                    k.Durumstr = reader.GetBoolean(3) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label";
                    Kategoriler.Add(k);
                }
                return Kategoriler;
            }
            catch
            {

                return null;
            }
            finally { con.Close(); }
        }
        public Kategoriler KategoriGetir(int ID)
        {
            try
            {
                cmd.CommandText = "SELECT * FROM Kategoriler WHERE ID=@ID";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("ID", ID);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                Kategoriler k = new Kategoriler();
                while (reader.Read())
                {
                    k.ID = reader.GetInt32(0);
                    k.Isim = reader.GetString(1);
                    k.Foto = reader.GetString(2);
                    k.Durum = reader.GetBoolean(3);
                    k.Durumstr = reader.GetBoolean(3) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label";
                }
                return k;

            }
            catch
            {

                return null;
            }
            finally { con.Close(); }
        }
        public bool KategoriDurumDegis(int ID)
        {
            try
            {
                Kategoriler k = KategoriGetir(ID);
                if (k.Durum)
                {
                    cmd.CommandText = "UPDATE Kategoriler SET DURUM=0 WHERE ID=@ID";
                }
                else
                {
                    cmd.CommandText = "UPDATE Kategoriler SET DURUM=1 WHERE ID=@ID";
                }
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("ID", ID);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {

                return false;
            }
            finally { con.Close(); }
        }
        public bool KategoriEkle(Kategoriler k)
        {
            try
            {
                cmd.CommandText = "INSERT INTO Kategoriler (Isim,Foto,Durum) VALUES @Isim,@Foto,@Durum) ";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("Isim", k.Isim);
                cmd.Parameters.AddWithValue("Foto", k.Foto);
                cmd.Parameters.AddWithValue("Durum", k.Durum);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally { con.Close(); }
        }
        public bool KategoriDüzenle(Kategoriler k)
        {
            try
            {
                cmd.CommandText = "UPDATE Kategoriler SET Isim=@Isim,Foto=@Foto,Durum=@Durum WHERE ID=@ID ";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("Isim", k.Isim);
                cmd.Parameters.AddWithValue("Foto", k.Foto);
                cmd.Parameters.AddWithValue("Durum", k.Durum);
                cmd.Parameters.AddWithValue("ID", k.ID);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally { con.Close(); }
        }
        #endregion

        #region Kullanici Tur Işlemleri
        public List<KullaniciTur> KulTurListele()
        {
            try
            {
                List<KullaniciTur> KulTur = new List<KullaniciTur>();
                cmd.CommandText = "SELECT*FROM KullaniciTur";
                cmd.Parameters.Clear();
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    KullaniciTur kulTur = new KullaniciTur();
                    kulTur.ID = reader.GetInt32(0);
                    kulTur.Isim = reader.GetString(1);
                    KulTur.Add(kulTur);
                }
                return KulTur;
            }
            catch
            {

                return null;
            }
            finally { con.Close(); }
        }
        #endregion

        #region Marka Islemleri
        public List<Markalar> MarkaListele()
        {
            try
            {
                List<Markalar> Markalar = new List<Markalar>();
                cmd.CommandText = "SELECT * FROM Markalar ";
                cmd.Parameters.Clear();
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Markalar M = new Markalar();
                    M.ID = reader.GetInt32(0);
                    M.Isim = reader.GetString(1);
                    M.Foto = reader.GetString(2);
                    M.Durum = reader.GetBoolean(3);
                    M.DurumStr = reader.GetBoolean(3) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label";
                    Markalar.Add(M);
                }
                return Markalar;
            }
            catch
            {

                return null;
            }
            finally { con.Close(); }
        }
        public List<Markalar> AktifMarkaListele()
        {
            try
            {
                List<Markalar> Markalar = new List<Markalar>();
                cmd.CommandText = "SELECT * FROM Markalar WHERE ID=@ID";
                cmd.Parameters.Clear();
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Markalar M = new Markalar();
                    M.ID = reader.GetInt32(0);
                    M.Isim = reader.GetString(1);
                    M.Foto = reader.GetString(2);
                    M.Durum = reader.GetBoolean(3);
                    M.DurumStr = reader.GetBoolean(3) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label";
                    Markalar.Add(M);
                }
                return Markalar;
            }
            catch
            {

                return null;
            }
            finally { con.Close(); }
        }
        public List<Markalar> MarkaListele(bool Durum)
        {
            try
            {
                List<Markalar> Markalar = new List<Markalar>();
                cmd.CommandText = "SELECT * FROM Markalar WHERE Durum=@Durum";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@Durum", Durum);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Markalar m = new Markalar();
                    m.ID = reader.GetInt32(0);
                    m.Isim = reader.GetString(1);
                    m.Foto = reader.GetString(2);
                    m.Durum = reader.GetBoolean(3);
                    m.DurumStr = reader.GetBoolean(3) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label";
                    Markalar.Add(m);
                }
                return Markalar;
            }
            catch
            {

                return null;
            }
            finally { con.Close(); }
        }
        public Markalar MarkaGetir(int ID)
        {
            try
            {
                cmd.CommandText = "SELECT * FROM Markalar WHERE ID=@ID";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("ID", ID);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                Markalar m = new Markalar();
                while (reader.Read())
                {
                    m.ID = reader.GetInt32(0);
                    m.Isim = reader.GetString(1);
                    m.Foto = reader.GetString(2);
                    m.Durum = reader.GetBoolean(3);
                    m.DurumStr = reader.GetBoolean(3) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label";
                }
                return m;

            }
            catch
            {

                return null;
            }
            finally { con.Close(); }
        }
        public bool MarkaDurumDegis(int ID)
        {
            try
            {
                Markalar m = MarkaGetir(ID);
                if (m.Durum)
                {
                    cmd.CommandText = "UPDATE Markalar SET DURUM=0 WHERE ID=@ID";
                }
                else
                {
                    cmd.CommandText = "UPDATE Markalar SET DURUM=1 WHERE ID=@ID";
                }
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("ID", ID);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {

                return false;
            }
            finally { con.Close(); }
        }
        public bool MarkaEkle(Markalar m)
        {
            try
            {
                cmd.CommandText = "INSERT INTO Markalar (Isim,Foto,Durum) VALUES @Isim,@Foto,@Durum) ";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("Isim", m.Isim);
                cmd.Parameters.AddWithValue("Foto", m.Foto);
                cmd.Parameters.AddWithValue("Durum", m.Durum);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally { con.Close(); }
        }
        public bool MarkaDüzenle(Markalar m)
        {
            try
            {
                cmd.CommandText = "UPDATE Markalar SET Isim=@Isim,Foto=@Foto,Durum=@Durum WHERE ID=@ID ";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("Isim", m.Isim);
                cmd.Parameters.AddWithValue("Foto", m.Foto);
                cmd.Parameters.AddWithValue("Durum", m.Durum);
                cmd.Parameters.AddWithValue("ID", m.ID);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally { con.Close(); }
        }
        #endregion

        #region Parça Işlemleri
        public List<Parcalar> ParcaListelle()
        {
            try
            {
                List<Parcalar> Parcalar = new List<Parcalar>();
                cmd.CommandText = "SELECT p.ID,p.Isim,p.KategoriID,k.Isim,p.MarkalarID,m.Isim,p.Ozet,p.Detay,p.Foto,p.Durum FROM Parcalar AS p JOIN Kategoriler AS k ON k.ID=p.KategoriID JOIN Markalar AS m ON m.ID=p.MarkalarID";
                cmd.Parameters.Clear();
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Parcalar p = new Parcalar();
                    p.ID = reader.GetInt32(0);
                    p.Isim = reader.GetString(1);
                    p.KategoriID = reader.GetInt32(2);
                    p.KategoriStr = reader.GetString(3);
                    p.MarkalarID = reader.GetInt32(4);
                    p.MarkaStr = reader.GetString(5);
                    p.Ozet = reader.GetString(6);
                    p.Detay = reader.GetString(7);
                    p.Foto = reader.GetString(8);
                    p.Durum = reader.GetBoolean(9);
                    p.DurumStr = reader.GetBoolean(9) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label";
                    Parcalar.Add(p);
                }
                return Parcalar;
            }
            catch
            {

                return null;
            }
            finally { con.Close(); }
        }
        public List<Parcalar> AktifparcaListele()
        {
            try
            {
                List<Parcalar> Parcalar = new List<Parcalar>();
                cmd.CommandText = "SELECT p.ID,p.Isim,p.KategoriID,k.Isim,p.MarkalarID,m.Isim,p.Ozet,p.Detay,p.Foto,p.Durum FROM Parcalar AS p JOIN Kategoriler AS k ON k.ID=p.KategoriID JOIN Markalar AS m ON m.ID=p.MarkalarID WHERE p.Durum=1";
                cmd.Parameters.Clear();
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Parcalar p = new Parcalar();
                    p.ID = reader.GetInt32(0);
                    p.Isim = reader.GetString(1);
                    p.KategoriID = reader.GetInt32(2);
                    p.KategoriStr = reader.GetString(3);
                    p.MarkalarID = reader.GetInt32(4);
                    p.MarkaStr = reader.GetString(5);
                    p.Ozet = reader.GetString(6);
                    p.Detay = reader.GetString(7);
                    p.Foto = reader.GetString(8);
                    p.Durum = reader.GetBoolean(9);
                    p.DurumStr = reader.GetBoolean(9) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label";
                    Parcalar.Add(p);
                }
                return Parcalar;
            }
            catch
            {
                return null;
            }
            finally { con.Close(); }
        }
        public List<Parcalar> KategoriyegGöreAktifparcaListele(int KategoriID)
        {
            try
            {
                List<Parcalar> Parcalar = new List<Parcalar>();
                cmd.CommandText = "SELECT p.ID,p.Isim,p.KategoriID,k.Isim,p.MarkalarID,m.Isim,p.Ozet,p.Detay,p.Foto,p.Durum FROM Parcalar AS p JOIN Kategoriler AS k ON k.ID=p.KategoriID JOIN Markalar AS m ON m.ID=p.MarkalarID WHERE p.Durum=1 AND p.KategoriID=@KategoriID";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@KategoriID", KategoriID);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Parcalar p = new Parcalar();
                    p.ID = reader.GetInt32(0);
                    p.Isim = reader.GetString(1);
                    p.KategoriID = reader.GetInt32(2);
                    p.KategoriStr = reader.GetString(3);
                    p.MarkalarID = reader.GetInt32(4);
                    p.MarkaStr = reader.GetString(5);
                    p.Ozet = reader.GetString(6);
                    p.Detay = reader.GetString(7);
                    p.Foto = reader.GetString(8);
                    p.Durum = reader.GetBoolean(9);
                    p.DurumStr = reader.GetBoolean(9) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label";
                    Parcalar.Add(p);
                }
                return Parcalar;
            }
            catch
            {
                return null;
            }
            finally { con.Close(); }
        }
        public List<Parcalar> MarkayaGöreAktifparcaListele(int MarkalarID)
        {
            try
            {
                List<Parcalar> Parcalar = new List<Parcalar>();
                cmd.CommandText = "SELECT p.ID,p.Isim,p.KategoriID,k.Isim,p.MarkalarID,m.Isim,p.Ozet,p.Detay,p.Foto,p.Durum FROM Parcalar AS p JOIN Kategoriler AS k ON k.ID=p.KategoriID JOIN Markalar AS m ON m.ID=p.MarkalarID WHERE p.Durum=1 AND p.MarkalarID=@MarkalarID";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@MarkalarID", MarkalarID);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Parcalar p = new Parcalar();
                    p.ID = reader.GetInt32(0);
                    p.Isim = reader.GetString(1);
                    p.KategoriID = reader.GetInt32(2);
                    p.KategoriStr = reader.GetString(3);
                    p.MarkalarID = reader.GetInt32(4);
                    p.MarkaStr = reader.GetString(5);
                    p.Ozet = reader.GetString(6);
                    p.Detay = reader.GetString(7);
                    p.Foto = reader.GetString(8);
                    p.Durum = reader.GetBoolean(9);
                    p.DurumStr = reader.GetBoolean(9) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label";
                    Parcalar.Add(p);
                }
                return Parcalar;
            }
            catch
            {
                return null;
            }
            finally { con.Close(); }
        }
        public Parcalar ParcaGetir(int ID)
        {
            try
            {
                cmd.CommandText = "SELECT p.ID,p.Isim,p.KategoriID,k.Isim,p.MarkalarID,m.Isim,p.Ozet,p.Detay,p.Foto,p.Durum FROM Parcalar AS p JOIN Kategoriler AS k ON k.ID=p.KategoriID JOIN Markalar AS m ON m.ID=p.MarkalarID WHERE p.ID=@ID";
                cmd.Parameters.Clear();
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                Parcalar p = new Parcalar();
                while (reader.Read())
                {
                    p.ID = reader.GetInt32(0);
                    p.Isim = reader.GetString(1);
                    p.KategoriID = reader.GetInt32(2);
                    p.KategoriStr = reader.GetString(3);
                    p.MarkalarID = reader.GetInt32(4);
                    p.MarkaStr = reader.GetString(5);
                    p.Ozet = reader.GetString(6);
                    p.Detay = reader.GetString(7);
                    p.Foto = reader.GetString(8);
                    p.Durum = reader.GetBoolean(9);
                    p.DurumStr = reader.GetBoolean(9) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label";
                }
                return p;
            }
            catch
            {

                return null;
            }
            finally { con.Close(); }
        }
        public bool ParcaDurumDegıs(int ID)
        {
            try
            {
                Parcalar p = ParcaGetir(ID);
                if (p.Durum)
                {
                    cmd.CommandText = "UPDATE Parcalar SET Durum=0 WHERE ID=@ID";

                }
                else
                {
                    cmd.CommandText = "UPDATE Parcalar SET Durum=1 WHERE ID=@ID";
                }
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@ID", ID);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally { con.Close(); }
        }
        public bool ParcaEkle(Parcalar p)
        {
            try
            {
                cmd.CommandText = "INSERT INTO Parcalar (Isim,KategoriID,MarkalarID,Ozet,Detay,Foto,Durum) VAlUES (@Isim,@KategoriID,@MarkalarID,@Ozet,@Detay,@Foto,@Durum)";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@Isim",p.Isim);
                cmd.Parameters.AddWithValue("@KategoriID", p.KategoriID);
                cmd.Parameters.AddWithValue("@MarkalarID", p.MarkalarID);
                cmd.Parameters.AddWithValue("@Ozet", p.Ozet);
                cmd.Parameters.AddWithValue("@Detay", p.Detay);
                cmd.Parameters.AddWithValue("@Foto", p.Foto);
                cmd.Parameters.AddWithValue("@Durum", p.Durum);
                con.Open() ;
                cmd.ExecuteNonQuery();
                return true;
            }
            catch 
            {
                return false;
            }
            finally { con.Close(); }
        }
        public bool ParcaDuzenle(Parcalar p)
        {
            try
            {
                cmd.CommandText = "UPDATES Parcalar SET Isim=@Isim,KategoriID=@KategoriID,MarkalarID=@MarkalarID,Ozet=@Ozet,Detay=@Detay,Foto=@Foto,Durum=@Durum WHERE ID=@ID ";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@Isim", p.Isim);
                cmd.Parameters.AddWithValue("@KategoriID", p.KategoriID);
                cmd.Parameters.AddWithValue("@MarkalarID", p.MarkalarID);
                cmd.Parameters.AddWithValue("@Ozet", p.Ozet);
                cmd.Parameters.AddWithValue("@Detay", p.Detay);
                cmd.Parameters.AddWithValue("@Foto", p.Foto);
                cmd.Parameters.AddWithValue("@Durum", p.Durum);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
            finally { con.Close(); }
        }
        #endregion
        #region Yorum İşlemleri
        public List<Yorumlar> YorumListele()
        {
            try
            {
                List<Yorumlar> Yorumlar= new List<Yorumlar>();
                cmd.CommandText = "SELECT yor.ID,yor.KullaniciID,kul.Isim,yor.ParcaID,par.Isim,yor.Içerik,yor.Durum FROM Yorumlar AS yor JOIN Kullanicilar AS kul ON kul.ID=yor.KullaniciID JOIN Parcalar AS par ON par.ID=yor.ParcaID";
                cmd.Parameters.Clear();
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Yorumlar yor= new Yorumlar();
                    yor.ID= reader.GetInt32(0);
                    yor.KullaniciID = reader.GetInt32(1);
                    yor.KullaniciStr = reader.GetString(2);
                    yor.ParcaID= reader.GetInt32(3);
                    yor.ParcaStr= reader.GetString(4);
                    yor.Içerik= reader.GetString(5);
                    yor.Durum= reader.GetBoolean(6);
                    yor.Durumstr= reader.GetBoolean(6) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label";
                    Yorumlar.Add(yor);
                }
                return Yorumlar;
            }
            catch 
            {

              return null;
            }
            finally { con.Close(); }
        }
        public List<Yorumlar> YorumListele(bool Durum)
        {
            try
            {
                List<Yorumlar> Yorumlar = new List<Yorumlar>();
                cmd.CommandText = "SELECT yor.ID,yor.KullaniciID,kul.Isim,yor.ParcaID,par.Isim,yor.Içerik,yor.Durum FROM Yorumlar AS yor JOIN Kullanicilar AS kul ON kul.ID=yor.KullaniciID JOIN Parcalar AS par ON par.ID=yor.ParcaID";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@Durum", Durum);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Yorumlar yor = new Yorumlar();
                    yor.ID = reader.GetInt32(0);
                    yor.KullaniciID = reader.GetInt32(1);
                    yor.KullaniciStr = reader.GetString(2);
                    yor.ParcaID = reader.GetInt32(3);
                    yor.ParcaStr = reader.GetString(4);
                    yor.Içerik = reader.GetString(5);
                    yor.Durum = reader.GetBoolean(6);
                    yor.Durumstr = reader.GetBoolean(6) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label";
                    Yorumlar.Add(yor);
                }
                return Yorumlar;
            }
            catch
            {

                return null;
            }
            finally { con.Close(); }
        }
        public Yorumlar YorumGetir(int ID)
        {
            try
            {
                List<Yorumlar> Yorumlar = new List<Yorumlar>();
                cmd.CommandText = "SELECT yor.ID,yor.KullaniciID,kul.Isim,yor.ParcaID,par.Isim,yor.Içerik,yor.Durum FROM Yorumlar AS yor JOIN Kullanicilar AS kul ON kul.ID=yor.KullaniciID JOIN Parcalar AS par ON par.ID=yor.ParcaID WHERE yor.ID=@ID";
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@ID",ID);
                con.Open();
                Yorumlar yor = new Yorumlar();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    yor.ID = reader.GetInt32(0);
                    yor.KullaniciID = reader.GetInt32(1);
                    yor.KullaniciStr = reader.GetString(2);
                    yor.ParcaID = reader.GetInt32(3);
                    yor.ParcaStr = reader.GetString(4);
                    yor.Içerik = reader.GetString(5);
                    yor.Durum = reader.GetBoolean(6);
                    yor.Durumstr = reader.GetBoolean(6) ? "<label style='color:green'>Aktif</label>" : "<label style='color:red'>Pasif</label";
                    Yorumlar.Add(yor);
                }
                return yor;
            }
            catch
            {

                return null;
            }
            finally { con.Close(); }
        }
        public bool YorumDurumDegis(int ID)
        {
            try
            {
                Yorumlar yor=YorumGetir(ID);
                if (yor.Durum)
                {
                    cmd.CommandText = "UPDATE Yorumlar SET Durum=0 WHERE ID=@ID";
                }
                else
                {
                    cmd.CommandText = "UPDATE Yorumlar SET Durum=1 WHERE ID=@ID";
                }
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("@ID", ID);
                con.Open();
                cmd.ExecuteNonQuery();
                return true;
            }
            catch 
            {
               return false;
            }
            finally { con.Close(); }
        }

        #endregion







    }

}

