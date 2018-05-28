using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Data;
using System.Drawing.Printing;
using System.IO;

namespace ParkingSystem
{
    public class MySql_class
    {
        protected MySql_class()
        {
            LoadKonfiguracija();
        }

        public static string serverName = "localhost";
        public static string dataBase = "Parking";
        public static string user = "is_parking";
        public static string password = "IS2014parking";
        public static string connectionString = "Database=" + dataBase + ";Data Source=" + serverName + ";User Id=" + user + ";Password=" + password + ";charset=utf8;Connect Timeout=5;use procedure bodies=false;";

        public static string m_strLogicalName = MySql_class.Instance.Konfiguracija["BarkodPrinter"];
        public static string korisnikID { get; set; }
        public static int korisnikAdmin { get; set; }

        private Dictionary<string, string> _konfiguracija = new Dictionary<string, string>();
        public Dictionary<string, string> Konfiguracija
        {
            get { return _konfiguracija; }
        }
        private static MySql_class _instance = null;
        public static MySql_class Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new MySql_class();
                return _instance;
            }
        }

        public void LoadKonfiguracija()
        {
            _konfiguracija.Clear();
            using (MySqlConnection con = OpenConnection())
            {
                MySqlCommand command = new MySqlCommand("sp_Konfiguracija_SelAll", con);
                command.CommandType = System.Data.CommandType.StoredProcedure;
                MySqlDataReader dr = command.ExecuteReader();

                if (dr != null)
                {
                    while (dr.Read())
                    {
                        string name = dr.IsDBNull(dr.GetOrdinal("Name")) ? String.Empty : dr.GetString(dr.GetOrdinal("Name"));
                        string value = dr.IsDBNull(dr.GetOrdinal("Value")) ? String.Empty : dr.GetString(dr.GetOrdinal("Value"));
                        if (!String.IsNullOrEmpty(name))
                            _konfiguracija.Add(name, value);
                    }
                }
            }
        }

        public bool IsPOSPrinterInstalled
        {
            get
            {
                foreach (string pName in PrinterSettings.InstalledPrinters)
                    if (pName.StartsWith(this.Konfiguracija["POSPrinterName"]))
                        return true;
                return false;
            }
        }

        public string IsPOSPrinterName
        {
            get
            {
                foreach (string pName in PrinterSettings.InstalledPrinters)
                    if (pName.StartsWith(this.Konfiguracija["POSPrinterName"]))
                        return pName.Trim();
                return "n/a";
            }
        }

        public static bool CheckConnection()
        {
            using (MySqlConnection con = OpenConnection())
            {
                if (con == null)
                    return false;
            }

            return true;
        }

        public static MySqlConnection OpenConnection()
        {
            MySqlConnection con = null;
            try
            {
                if (String.IsNullOrEmpty(connectionString))
                    return null;

                con = new MySqlConnection(connectionString);
                con.Open();
                return con;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n"
                               + "Konekcija nije ostvarena!");
            }

            return null;
        }

        public static int Validate(string korisnickoIme, string lozinka, ref int Prijavljen)
        {
            try
            {
                using (MySqlConnection con = OpenConnection())
                {
                    if (con == null)
                        return 0;
                    MySqlCommand command = new MySqlCommand("sp_ValidateKorisnik", con);
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.Add(new MySqlParameter("@pKorisnickoIme", MySqlDbType.VarChar)).Value = korisnickoIme;
                    command.Parameters.Add(new MySqlParameter("@pLozinka", MySqlDbType.VarChar)).Value = lozinka;
                    command.Parameters.Add(new MySqlParameter("@pID", MySqlDbType.Int32)).Direction = System.Data.ParameterDirection.Output;
                    command.Parameters.Add(new MySqlParameter("@pPrijavljen", MySqlDbType.Int32)).Direction = System.Data.ParameterDirection.Output;
                    command.Parameters.Add(new MySqlParameter("@pAdmin", MySqlDbType.Int32)).Direction = System.Data.ParameterDirection.Output;
                    command.ExecuteNonQuery();

                    con.Close();
                    Prijavljen = (int)command.Parameters["@pPrijavljen"].Value;
                    korisnikID = command.Parameters["@pId"].Value.ToString();
                    korisnikAdmin = (int)command.Parameters["@pAdmin"].Value;

                    return int.Parse(korisnikID);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return 0;
        }

        public static void LogOut()
        {
            using (MySqlConnection con = OpenConnection())
            {
                if (con == null)
                    return;

                MySqlCommand command = new MySqlCommand("sp_LogOutKorisnik", con);
                command.CommandType = System.Data.CommandType.StoredProcedure;
                command.Parameters.Add(new MySqlParameter("@pID", MySqlDbType.Int32)).Value = int.Parse(korisnikID);
                command.ExecuteNonQuery();

                con.Close();
            }
        }

        public static bool izvrsiProceduru(string procedure)
        {
            using (MySqlConnection con = OpenConnection())
            {
                try
                {
                    if (con == null)
                        return false;

                    MySqlCommand command = new MySqlCommand(procedure, con);
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.ExecuteNonQuery();

                    con.Close();
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    return false;
                }
            }
        }

        public static bool SaveRacun(Racun noviRacun)
        {
            try
            {
                using (MySqlConnection con = OpenConnection())
                {
                    if (con == null)
                        return false;

                    MySqlCommand command = new MySqlCommand("sp_InsertNoviRacun", con);
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.Add(new MySqlParameter("@pBarkod", MySqlDbType.String)).Value = noviRacun.Barkod.Trim();
                    command.Parameters.Add(new MySqlParameter("@pIsprintan", MySqlDbType.Int32)).Value = noviRacun.Isprintan;
                    command.Parameters.Add(new MySqlParameter("@pOperaterID", MySqlDbType.Int32)).Value = noviRacun.OperaterID;
                    command.Parameters.Add(new MySqlParameter("@pKartica", MySqlDbType.Int32)).Value = noviRacun.Kartica;
                    
                    command.ExecuteNonQuery();
                    con.Close();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        public static void FillDataTableByDate(DataTable dt, DateTimePicker dtpOd, DateTimePicker dtpDo, string procedura)
        {
            try
            {
                using (MySqlConnection con = OpenConnection())
                {
                    if (con == null)
                        return;

                    MySqlCommand command = new MySqlCommand(procedura, con);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add(new MySqlParameter("@pDatumOd", MySqlDbType.Date)).Value = dtpOd.Value.Date;
                    command.Parameters.Add(new MySqlParameter("@pDatumDo", MySqlDbType.Date)).Value = dtpDo.Value.Date;
                    MySqlDataAdapter adapter = new MySqlDataAdapter(command);
                    adapter.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\nDošlo je do greške!!!");
            }
        }

        public static void FillDataTable(DataTable dt, string procedura, string uslov)
        {
            try
            {
                using (MySqlConnection con = OpenConnection())
                {
                    if (con == null)
                        return;

                    MySqlCommand command = new MySqlCommand(procedura, con);
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add(new MySqlParameter("@pUslov", MySqlDbType.String)).Value = uslov;
                    
                    MySqlDataAdapter adapter = new MySqlDataAdapter(command);
                    adapter.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\nDošlo je do greške!!!");
            }
        }

        public static void FillDataTable(DataTable dt, string procedura)
        {
            try
            {
                using (MySqlConnection con = OpenConnection())
                {
                    if (con == null)
                        return;

                    MySqlCommand command = new MySqlCommand(procedura, con);
                    command.CommandType = CommandType.StoredProcedure;
                    MySqlDataAdapter adapter = new MySqlDataAdapter(command);
                    adapter.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n\nDošlo je do greške!!!");
            }
        }

        public static bool SaveKomentar(string komentar, int id)
        {
            try
            {
                using (MySqlConnection con = OpenConnection())
                {
                    if (con == null)
                        return false;

                    MySqlCommand command = new MySqlCommand("sp_InsertKomentar", con);
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.Add(new MySqlParameter("@pKomentar", MySqlDbType.String)).Value = komentar;
                    command.Parameters.Add(new MySqlParameter("@pID", MySqlDbType.Int32)).Value = id;
                    command.ExecuteNonQuery();
                    con.Close();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }


        public static bool ZakljuciRacun(Racun racun)
        {
            try
            {
                using (MySqlConnection con = OpenConnection())
                {
                    if (con == null)
                        return false;

                    MySqlCommand command = new MySqlCommand("sp_ZakljuciRacun", con);
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.Add(new MySqlParameter("@pID", MySqlDbType.Int32)).Value = racun.ID;
                    command.Parameters.Add(new MySqlParameter("@pDatumIzlaska", MySqlDbType.DateTime)).Value = racun.DatumIzlaza;
                    command.Parameters.Add(new MySqlParameter("@pBrojSati", MySqlDbType.Decimal)).Value = racun.BrojSati;
                    command.Parameters.Add(new MySqlParameter("@pIznos", MySqlDbType.Decimal)).Value = racun.Iznos;
                    command.Parameters.Add(new MySqlParameter("@pZakljucen", MySqlDbType.Int32)).Value = racun.Zakljucen;
                    command.Parameters.Add(new MySqlParameter("@pModifikator", MySqlDbType.Int32)).Value = racun.ModifikatorID;
                    command.Parameters.Add(new MySqlParameter("@pIsprintan", MySqlDbType.Int32)).Value = racun.Isprintan;
                    command.Parameters.Add(new MySqlParameter("@pCijena", MySqlDbType.Decimal)).Value = racun.Cijena;
                    command.Parameters.Add(new MySqlParameter("@pStopaPDV", MySqlDbType.Decimal)).Value = racun.StopaPDV;
                    command.Parameters.Add(new MySqlParameter("@pIznosPDV", MySqlDbType.Decimal)).Value = racun.IznosPDV;

                    command.ExecuteNonQuery();
                    con.Close();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        public static void FillDSreport(string procedureName, DataTable dt, DateTime datumOd, DateTime datumDo)// Dictionary<string, object> parameters)
        {
            MySqlCommand command = null;

            try
            {
                using (MySqlConnection con = OpenConnection())
                {
                    if (con == null)
                        return;

                    command = new MySqlCommand(procedureName, con);
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    if (command == null)
                        return;
                    //if (parameters != null && parameters.Count > 0)
                    //{
                    //    MySqlCommandBuilder.DeriveParameters(command);
                    //    foreach (System.Collections.Generic.KeyValuePair<string, object> par in parameters)
                    //    {
                    //        if (String.IsNullOrEmpty(par.Key))
                    //            continue;
                    //        string parameterName = "@" + par.Key;
                    //        if (command.Parameters.Contains(parameterName))
                    //            command.Parameters[parameterName].Value = par.Value;
                    //    }
                    //}

                    command.Parameters.Add(new MySqlParameter("@odDatuma", MySqlDbType.DateTime)).Value = datumOd;
                    command.Parameters.Add(new MySqlParameter("@doDatuma", MySqlDbType.DateTime)).Value = datumDo;

                    MySqlDataAdapter da = new MySqlDataAdapter(command);
                    command.CommandTimeout = 2600;
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public static void FillPOSpromet(string procedureName, DataTable dt, DateTime datumOd, DateTime datumDo)
        {
            MySqlCommand command = null;

            try
            {
                using (MySqlConnection con = OpenConnection())
                {
                    if (con == null)
                        return;

                    command = new MySqlCommand(procedureName, con);
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    if (command == null)
                        return;

                    command.Parameters.Add(new MySqlParameter("@odDatuma", MySqlDbType.DateTime)).Value = datumOd;
                    command.Parameters.Add(new MySqlParameter("@doDatuma", MySqlDbType.DateTime)).Value = datumDo;
                    command.Parameters.Add(new MySqlParameter("@pID", MySqlDbType.Int32)).Value = int.Parse(MySql_class.korisnikID);

                    MySqlDataAdapter da = new MySqlDataAdapter(command);
                    command.CommandTimeout = 600;
                    da.Fill(dt);
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public static void IsprintanSava(int id)
        {
            try
            {
                using (MySqlConnection con = OpenConnection())
                {
                    if (con == null)
                        return;

                    MySqlCommand command = new MySqlCommand("sp_IsprintanSave", con);
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.Add(new MySqlParameter("@pID", MySqlDbType.Int32)).Value = id;
                    command.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
        }

        public static void InsertOtvaranjeZatvaranje(int Ulaz, int Izlaz, int Otvaranje, int Zatvaranje)
        {
            try
            {
                using (MySqlConnection con = OpenConnection())
                {
                    if (con == null)
                        return;

                    MySqlCommand command = new MySqlCommand("sp_InsertOtvaranjeZatvaranje", con);
                    command.CommandType = System.Data.CommandType.StoredProcedure;

                    command.Parameters.Add(new MySqlParameter("@pUlaz", MySqlDbType.Int32)).Value = Ulaz;
                    command.Parameters.Add(new MySqlParameter("@pIzlaz", MySqlDbType.Int32)).Value = Izlaz;
                    command.Parameters.Add(new MySqlParameter("@pOtvaranje", MySqlDbType.Int32)).Value = Otvaranje;
                    command.Parameters.Add(new MySqlParameter("@pZatvaranje", MySqlDbType.Int32)).Value = Zatvaranje;
                    command.Parameters.Add(new MySqlParameter("@pID", MySqlDbType.Int32)).Value = MySql_class.korisnikID;

                    command.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
        }

        public static bool InsertKartica(string barkod, DateTime vaziDo, string tablice)
        {
            try
            {
                using (MySqlConnection con = OpenConnection())
                {
                    if (con == null)
                        return false;

                    MySqlCommand command = new MySqlCommand("sp_InsertKartica", con);
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.Add(new MySqlParameter("@pBarkod", MySqlDbType.String)).Value = barkod.Trim();
                    command.Parameters.Add(new MySqlParameter("@pVaziDo", MySqlDbType.DateTime)).Value = vaziDo.AddHours(23).AddMinutes(59).AddSeconds(59);
                    command.Parameters.Add(new MySqlParameter("@pTablice", MySqlDbType.String)).Value = tablice.Trim();
                    command.Parameters.Add(new MySqlParameter("@pOperaterID", MySqlDbType.Int32)).Value = MySql_class.korisnikID;

                    command.ExecuteNonQuery();
                    con.Close();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        public static bool DeleteKartica(string barkod)
        {
            try
            {
                using (MySqlConnection con = OpenConnection())
                {
                    if (con == null)
                        return false;

                    MySqlCommand command = new MySqlCommand("sp_DeleteKartica", con);
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.Add(new MySqlParameter("@pBarkod", MySqlDbType.String)).Value = barkod.Trim();
                    command.Parameters.Add(new MySqlParameter("@pModifikatorID", MySqlDbType.Int32)).Value = MySql_class.korisnikID;

                    command.ExecuteNonQuery();
                    con.Close();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        public static bool InsertKarticaDana(string barkod, int dana, string tablice)
        {
            try
            {
                using (MySqlConnection con = OpenConnection())
                {
                    if (con == null)
                        return false;

                    MySqlCommand command = new MySqlCommand("sp_InsertKarticaDana", con);
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.Add(new MySqlParameter("@pBarkod", MySqlDbType.String)).Value = barkod.Trim();
                    command.Parameters.Add(new MySqlParameter("@pVaziDana", MySqlDbType.Int32)).Value = dana;
                    command.Parameters.Add(new MySqlParameter("@pTablice", MySqlDbType.String)).Value = tablice.Trim();
                    command.Parameters.Add(new MySqlParameter("@pOperaterID", MySqlDbType.Int32)).Value = MySql_class.korisnikID;

                    command.ExecuteNonQuery();
                    con.Close();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        public static void InsertKarticaVaziDana(string barkod, int vaziDana)
        {
            try
            {
                using (MySqlConnection con = OpenConnection())
                {
                    if (con == null)
                        return;

                    MySqlCommand command = new MySqlCommand("sp_KarticaVaziDana", con);
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.Add(new MySqlParameter("@pBarkod", MySqlDbType.String)).Value = barkod.Trim();
                    command.Parameters.Add(new MySqlParameter("@pOperaterID", MySqlDbType.Int32)).Value = MySql_class.korisnikID;
                    command.Parameters.Add(new MySqlParameter("@pVaziDana", MySqlDbType.Int32)).Value = vaziDana;

                    command.ExecuteNonQuery();
                    con.Close();
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
        }

        public static bool StornoSave(Racun racun)
        {
            try
            {
                using (MySqlConnection con = OpenConnection())
                {
                    if (con == null)
                        return false;

                    MySqlCommand command = new MySqlCommand("sp_InsertStornoRacun", con);
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.Add(new MySqlParameter("@pBarkod", MySqlDbType.String)).Value = racun.Barkod.Trim();                  
                    command.Parameters.Add(new MySqlParameter("@pDatumUlaska", MySqlDbType.DateTime)).Value = racun.DatumUlaza;
                    command.Parameters.Add(new MySqlParameter("@pDatumIzlaska", MySqlDbType.DateTime)).Value = racun.DatumIzlaza;
                    command.Parameters.Add(new MySqlParameter("@pBrojSati", MySqlDbType.Decimal)).Value = racun.BrojSati *(-1);
                    command.Parameters.Add(new MySqlParameter("@pIznos", MySqlDbType.Decimal)).Value = racun.Iznos * (-1);     
                    command.Parameters.Add(new MySqlParameter("@pModifikator", MySqlDbType.Int32)).Value = int.Parse(MySql_class.korisnikID);
                    command.Parameters.Add(new MySqlParameter("@pCijena", MySqlDbType.Decimal)).Value = racun.Cijena;
                    command.Parameters.Add(new MySqlParameter("@pStopaPDV", MySqlDbType.Decimal)).Value = racun.StopaPDV;
                    command.Parameters.Add(new MySqlParameter("@pIznosPDV", MySqlDbType.Decimal)).Value = racun.IznosPDV * (-1);

                    command.ExecuteNonQuery();
                    con.Close();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        public static void StorniranSavaID(int id)
        {
            try
            {
                using (MySqlConnection con = OpenConnection())
                {
                    if (con == null)
                        return;

                    MySqlCommand command = new MySqlCommand("sp_StorniranSave", con);
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.Add(new MySqlParameter("@pID", MySqlDbType.Int32)).Value = id;
                    command.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
        }

        public static void UpdateKonfiguracija(string name, string value)
        {
            try
            {
                using (MySqlConnection con = OpenConnection())
                {
                    if (con == null)
                        return;

                    MySqlCommand command = new MySqlCommand("sp_KonfiguracijaUpdate", con);
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.Add(new MySqlParameter("@pName", MySqlDbType.String)).Value = name;
                    command.Parameters.Add(new MySqlParameter("@pValue", MySqlDbType.String)).Value = value;
                    command.ExecuteNonQuery();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
        }

        public static bool UpdateKorisnik(int id, string ime, string prezime, string korisnik, string lozinka, bool admin, bool aktivan)
        {
            try
            {
                using (MySqlConnection con = OpenConnection())
                {
                    if (con == null)
                        return false;

                    MySqlCommand command = new MySqlCommand("sp_OperaterUpdate", con);
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.Add(new MySqlParameter("@pID", MySqlDbType.Int32)).Value = id;
                    command.Parameters.Add(new MySqlParameter("@pIme", MySqlDbType.String)).Value = ime;
                    command.Parameters.Add(new MySqlParameter("@pPrezime", MySqlDbType.String)).Value = prezime;
                    command.Parameters.Add(new MySqlParameter("@pKorisnik", MySqlDbType.String)).Value = korisnik;
                    command.Parameters.Add(new MySqlParameter("@pLozinka", MySqlDbType.String)).Value = lozinka;
                    command.Parameters.Add(new MySqlParameter("@pAdmin", MySqlDbType.Int16)).Value = admin;
                    command.Parameters.Add(new MySqlParameter("@pAktivan", MySqlDbType.Int16)).Value = aktivan;

                    command.ExecuteNonQuery();
                    con.Close();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }

        public static bool InsertKorisnik(string ime, string prezime, string korisnik, string lozinka, bool admin, bool aktivan)
        {
            try
            {
                using (MySqlConnection con = OpenConnection())
                {
                    if (con == null)
                        return false;

                    MySqlCommand command = new MySqlCommand("sp_InsertNoviOperater", con);
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    command.Parameters.Add(new MySqlParameter("@pIme", MySqlDbType.String)).Value = ime;
                    command.Parameters.Add(new MySqlParameter("@pPrezime", MySqlDbType.String)).Value = prezime;
                    command.Parameters.Add(new MySqlParameter("@pKorisnik", MySqlDbType.String)).Value = korisnik;
                    command.Parameters.Add(new MySqlParameter("@pLozinka", MySqlDbType.String)).Value = lozinka;
                    command.Parameters.Add(new MySqlParameter("@pAdmin", MySqlDbType.Int16)).Value = admin;
                    command.Parameters.Add(new MySqlParameter("@pAktivan", MySqlDbType.Int16)).Value = aktivan;

                    command.ExecuteNonQuery();
                    con.Close();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }
    }
}
