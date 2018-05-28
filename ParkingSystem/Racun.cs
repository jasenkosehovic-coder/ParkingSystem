using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using OnBarcode.Barcode.WinForms;
using OnBarcode.Barcode;
using System.Data;
using System.Configuration;
using Microsoft.PointOfService;
using System.IO;
using System.Drawing;

namespace ParkingSystem
{
    public class Racun
    {
        public int ID { get; set; }
        public string Barkod { get; set; }
        public DateTime DatumUlaza { get; set; }
        public DateTime DatumIzlaza { get; set; }
        public decimal BrojSati { get; set; }
        public decimal Cijena { get; set; }
        public decimal Iznos { get; set; }
        public int OperaterID { get; set; }
        public bool Isprintan { get; set; }
        public bool Storniran { get; set; }
        public bool Zakljucen { get; set; }
        public bool ZatvorenDan { get; set; }
        public bool Kartica { get; set; }
        public bool Fiskaliziran { get; set; }
        public int BrojFiskalni { get; set; }
        public int BrojReklamirani { get; set; }
        public DateTime FiskalniDatum { get; set; }
        public string Komentar { get; set; }
        public int ModifikatorID { get; set; }
        public DateTime VrijemeModifikacije { get; set; }
        public decimal StopaPDV { get; set; }
        public decimal IznosPDV { get; set; }

        public string GenerateBarkod(string _data, string _filename)
        {
            try
            {
                Linear barcode = new Linear();
                barcode.Type = BarcodeType.CODE11;
                barcode.Data = _data;
                barcode.drawBarcode(_filename);
                return barcode.Data;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static void FindRacunByBarkod(string barkod, ref Racun zatvoriRacun)
        {
            try
            {
                DataTable dt = new DataTable();
                if (barkod.Length > 12)
                    barkod = barkod.Substring(0, 12);
                MySql_class.FillDataTable(dt, "sp_ZatvoriRacunByBarkod", barkod);
                if (dt.Rows.Count == 0)
                    return;
                else
                {
                        zatvoriRacun = new Racun();
                        zatvoriRacun.ID = int.Parse(dt.Rows[0]["ID"].ToString().Trim());
                        zatvoriRacun.Barkod = dt.Rows[0]["Barkod"].ToString().Trim();
                        zatvoriRacun.DatumUlaza = DateTime.Parse(dt.Rows[0]["DatumUlaska"].ToString().Trim());
                        zatvoriRacun.OperaterID = int.Parse(dt.Rows[0]["OperaterID"].ToString().Trim());
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static void FindRacunByBroj(string broj, ref Racun zatvoriRacun, string pos)
        {
            try
            {
                DataTable dt = new DataTable();
                if (pos == "POSPrint")
                    MySql_class.FillDataTable(dt, "sp_POSPrintRacunByBroj", broj);
                else
                    MySql_class.FillDataTable(dt, "sp_ZatvoriRacunByBroj", broj);
                if (dt.Rows.Count == 0)
                    return;
                else
                {
                    if (dt.Rows.Count > 1)
                        return;
                    else
                    {
                        zatvoriRacun = new Racun();
                        zatvoriRacun.ID = int.Parse(dt.Rows[0]["ID"].ToString().Trim());
                        zatvoriRacun.Barkod = dt.Rows[0]["Barkod"].ToString().Trim();
                        zatvoriRacun.DatumUlaza = DateTime.Parse(dt.Rows[0]["DatumUlaska"].ToString().Trim());
                        zatvoriRacun.OperaterID = int.Parse(dt.Rows[0]["OperaterID"].ToString().Trim());
                        zatvoriRacun.Isprintan = false;
                        if (pos == "POSPrint")
                        {
                            zatvoriRacun.Cijena = decimal.Parse(dt.Rows[0]["Cijena"].ToString().Trim());
                            zatvoriRacun.DatumIzlaza = DateTime.Parse(dt.Rows[0]["DatumIzlaska"].ToString().Trim());
                            zatvoriRacun.Iznos = decimal.Parse(dt.Rows[0]["Iznos"].ToString().Trim());
                            zatvoriRacun.IznosPDV = decimal.Parse(dt.Rows[0]["IznosPDV"].ToString().Trim());
                            zatvoriRacun.StopaPDV = decimal.Parse(dt.Rows[0]["StopaPDV"].ToString().Trim());
                            zatvoriRacun.Kartica = false;
                            zatvoriRacun.Zakljucen = true;
                            zatvoriRacun.BrojSati = decimal.Parse(dt.Rows[0]["BrojSati"].ToString().Trim());
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static bool PrintPOS(Racun _racun, ref PosPrinter m_Printer)
        {
            try
            {
                if (MySql_class.Instance.Konfiguracija["TermalniPOS"] == "1")
                {
    
                    if (m_Printer.CapRecPresent)
                    {
                        //Batch processing mode
                        m_Printer.TransactionPrint(PrinterStation.Receipt
                            , PrinterTransactionControl.Transaction);

                        m_Printer.PrintNormal(PrinterStation.Receipt, MySql_class.Instance.Konfiguracija["NazivUstanove"] + "\n");
                        m_Printer.PrintNormal(PrinterStation.Receipt, MySql_class.Instance.Konfiguracija["AdresaUstanove"] + "\n");
                        m_Printer.PrintNormal(PrinterStation.Receipt, MySql_class.Instance.Konfiguracija["PDVBroj"] + "\n");
                        m_Printer.PrintNormal(PrinterStation.Receipt, _racun.DatumIzlaza.ToString() + "\n\n\n");

                        //Make 5mm speces
                        //m_Printer.PrintNormal(PrinterStation.Receipt, "\u001b|500uF");

                        m_Printer.PrintNormal(PrinterStation.Receipt, "  Rekapitulacija naplačenog iznosa za: \n");
                        m_Printer.PrintNormal(PrinterStation.Receipt, "        Fiskalni račun br:  " + _racun.ID.ToString() + "\n");
                        m_Printer.PrintNormal(PrinterStation.Receipt, "            Račun br:  " + _racun.ID.ToString() + "\n\n");
                        m_Printer.PrintNormal(PrinterStation.Receipt, "-----------------------------------------\n");
                        m_Printer.PrintNormal(PrinterStation.Receipt, "Broj - Naziv - Vrijeme izlaza\n");
                        m_Printer.PrintNormal(PrinterStation.Receipt, "T PDV% - Sati - Cijena - RCP% - Iznos\n");
                        m_Printer.PrintNormal(PrinterStation.Receipt, "-----------------------------------------\n");
                        m_Printer.PrintNormal(PrinterStation.Receipt, _racun.ID.ToString() + "  Naplata parkinga za period:\n");
                        m_Printer.PrintNormal(PrinterStation.Receipt, _racun.DatumUlaza.ToString() + " - " + _racun.DatumIzlaza.ToString());
                        m_Printer.PrintNormal(PrinterStation.Receipt, " " + String.Format("{0:0}", _racun.StopaPDV) + "%   " + String.Format("{0:0.00}", _racun.BrojSati) + "   " + String.Format("{0:0.00}", _racun.Cijena) + "   0%   " + String.Format("{0:0.00}", _racun.Iznos));
                        m_Printer.PrintNormal(PrinterStation.Receipt, "----------------------------------------\n");

                        m_Printer.PrintNormal(PrinterStation.Receipt, "UKUPNO ZA PLAĆANJE:" + MySql_class.Instance.Konfiguracija["Valuta"] + String.Format("{0:0.00}", _racun.Iznos) + "\n");
                        m_Printer.PrintNormal(PrinterStation.Receipt, "Cijena dnevne karte: " + MySql_class.Instance.Konfiguracija["DnevnaKarta"] + MySql_class.Instance.Konfiguracija["Valuta"] + "\n\n");

                        m_Printer.PrintNormal(PrinterStation.Receipt, "---------------------------------------\n");
                        m_Printer.PrintNormal(PrinterStation.Receipt, "         *Hvala na posjeti !*\n");
                        m_Printer.PrintNormal(PrinterStation.Receipt, "         " + DateTime.Now.ToString() + "  \n\n\n");

                        //rezac
                        m_Printer.PrintNormal(PrinterStation.Receipt, "\u001b|fP");
                        //otvori ladicu
                        m_Printer.PrintNormal(PrinterStation.Receipt, ASCIIEncoding.ASCII.GetString(new byte[] { 27, 112, 48, 255, 255 }));
                        //(new byte[] { 27, 112, 48, 55, 121 }));
                        //((char)16 + (char)20 + (char)1 + (char)0 + (char)2).ToString());

                        //print all the buffer data. and exit the batch processing mode.
                        m_Printer.TransactionPrint(PrinterStation.Receipt
                            , PrinterTransactionControl.Normal);

                        return true;
                    }
                    else
                        return false;
                }

                if(!MySql_class.Instance.IsPOSPrinterInstalled)
                    return false;
                
                string imePrintera = MySql_class.Instance.IsPOSPrinterName;
                Print printanje = new Print();

                if (printanje.PrinterSpreman(imePrintera))
                {
                    if (MySql_class.Instance.Konfiguracija["TermalniPOS"] == "0" && MySql_class.Instance.Konfiguracija["POSPrinterName"] == imePrintera)
                    {
                        string output = printanje.GetPrintString("rekapitulacija", _racun);
                        if (!String.IsNullOrEmpty(output))
                        {
                            PrintThroughDriver.SendStringToPrinter(MySql_class.Instance.Konfiguracija["POSPrinterName"], output);
                            return true;
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
                return false;
            }

            return false;
        }

        public static bool PrintBarkod(Racun noviRacun, PosPrinter m_Printer)
        {
            try
            {
                if (m_Printer.CapRecPresent)
                {
                    
                    //Batch processing mode
                    m_Printer.TransactionPrint(PrinterStation.Receipt
                        , PrinterTransactionControl.Transaction);


                    // Get the file path for the bitmap (which is located in the current directory)
                    string strCurDir = Directory.GetCurrentDirectory();
                    //string strFilePath = strCurDir.Substring(0, strCurDir.LastIndexOf("System") + "System\\".Length);

                    // Append the bitmap file name
                    //strFilePath += "Logo.bmp";
                    strCurDir += "\\Logo.bmp";
                    // Create the bitmap object from the file
                    Bitmap bitmap = null;
                    bitmap = new Bitmap(strCurDir, true);

                    // Call the Print Memory Bitmap function
                    m_Printer.PrintMemoryBitmap(PrinterStation.Receipt, bitmap, m_Printer.RecLineWidth, PosPrinter.PrinterBitmapCenter);

                    m_Printer.PrintNormal(PrinterStation.Receipt, "\n--------Parking " + MySql_class.Instance.Konfiguracija["NazivUstanove"] + "--------\n\n");
                    m_Printer.PrintNormal(PrinterStation.Receipt, "Tel: " + MySql_class.Instance.Konfiguracija["Telefon"] + "\n\n");
                    m_Printer.PrintNormal(PrinterStation.Receipt, "Vrijeme ulaska: " + noviRacun.DatumUlaza + "\n");
                    //m_Printer.PrintNormal(PrinterStation.Receipt, "Račun broj: " + noviRacun.ID + "\n");

                    //Make 5mm speces
                    //m_Printer.PrintNormal(PrinterStation.Receipt, "\u001b|500uF");

                    if (m_Printer.CapRecBarCode == true)
                    {
                        //Barcode printing
                        m_Printer.PrintBarCode(PrinterStation.Receipt, noviRacun.Barkod.Trim(),
                            BarCodeSymbology.EanJan13, 100,
                            300, PosPrinter.PrinterBarCodeCenter,
                            BarCodeTextPosition.Below);
                    }
                    else
                        return false;

                    m_Printer.PrintNormal(PrinterStation.Receipt, "\nGubitak tiketa: " + MySql_class.Instance.Konfiguracija["DnevnaKarta"] + MySql_class.Instance.Konfiguracija["Valuta"] + "\n");
                    m_Printer.PrintNormal(PrinterStation.Receipt, "Cijena jednog sata: " + MySql_class.Instance.Konfiguracija["CijenaSata"] + MySql_class.Instance.Konfiguracija["Valuta"] + "\n");
                    m_Printer.PrintNormal(PrinterStation.Receipt, "Cijena jednog dana: " + MySql_class.Instance.Konfiguracija["DnevnaKarta"] + MySql_class.Instance.Konfiguracija["Valuta"] + "\n");
                    m_Printer.PrintNormal(PrinterStation.Receipt, "Tolerancija: " + MySql_class.Instance.Konfiguracija["Tolerancija"] + " min\n\n");
                    //rezac
                    m_Printer.PrintNormal(PrinterStation.Receipt, "\u001b|fP");
                    //otvori ladicu
                    m_Printer.PrintNormal(PrinterStation.Receipt, ASCIIEncoding.ASCII.GetString(new byte[] { 27, 112, 48, 255, 255 }));
                    //(new byte[] { 27, 112, 48, 55, 121 }));
                    //((char)16 + (char)20 + (char)1 + (char)0 + (char)2).ToString());

                    //print all the buffer data. and exit the batch processing mode.
                    m_Printer.TransactionPrint(PrinterStation.Receipt
                        , PrinterTransactionControl.Normal);

                    return true;
                }
                else
                    return false;

            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
                return false;
            }
        }

        public static bool FindBarkod(string barkod)
        {
            try
            {
                DataTable dt = new DataTable();
                MySql_class.FillDataTable(dt, "sp_FindKard", barkod);
                if (dt.Rows.Count == 0)
                    return false;
                int vaziDana = int.Parse(dt.Rows[0]["VaziDana"].ToString().Trim());
                if (vaziDana > 0 && dt.Rows[0]["Datum"].ToString().Trim() == "")
                    MySql_class.InsertKarticaVaziDana(barkod, vaziDana);

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static bool OtvoriRampuUlaz(PosPrinter m_Printer)
        {
            try
            {   
                if (m_Printer.CapRecPresent)
                {
                    //Batch processing mode
                    m_Printer.TransactionPrint(PrinterStation.Receipt
                        , PrinterTransactionControl.Transaction);

                    //otvori ladicu
                    m_Printer.PrintNormal(PrinterStation.Receipt, ASCIIEncoding.ASCII.GetString(new byte[] { 27, 112, 48, 255, 255 }));
                    //(new byte[] { 27, 112, 48, 55, 121 }));
                    //((char)16 + (char)20 + (char)1 + (char)0 + (char)2).ToString());

                    //print all the buffer data. and exit the batch processing mode.
                    m_Printer.TransactionPrint(PrinterStation.Receipt
                        , PrinterTransactionControl.Normal);

                    return true;
                }
                else
                    return false;

            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message);
                return false;
            }
        }

        public static bool OtvoriRampuIzlaz(ref PosPrinter m_Printer)
        {
            try
            {
                if (MySql_class.Instance.Konfiguracija["TermalniPOS"] == "1")
                {
                    if (m_Printer.CapRecPresent)
                    {
                        //Batch processing mode
                        m_Printer.TransactionPrint(PrinterStation.Receipt
                            , PrinterTransactionControl.Transaction);

                        //otvori ladicu
                        m_Printer.PrintNormal(PrinterStation.Receipt, ASCIIEncoding.ASCII.GetString(new byte[] { 27, 112, 48, 255, 255 }));
                        //(new byte[] { 27, 112, 48, 55, 121 }));
                        //((char)16 + (char)20 + (char)1 + (char)0 + (char)2).ToString());

                        //print all the buffer data. and exit the batch processing mode.
                        m_Printer.TransactionPrint(PrinterStation.Receipt
                            , PrinterTransactionControl.Normal);

                        return true;
                    }
                    else
                        return false;
                }

                if (!MySql_class.Instance.IsPOSPrinterInstalled)
                    return false;

                string imePrintera = MySql_class.Instance.IsPOSPrinterName;
                Print printanje = new Print();

                if (printanje.PrinterSpreman(imePrintera))
                {
                    if (MySql_class.Instance.Konfiguracija["TermalniPOS"] == "0" && MySql_class.Instance.Konfiguracija["POSPrinterName"] == imePrintera)
                    {
                        string output = printanje.GetPrintStringOtvori();
                        if (!String.IsNullOrEmpty(output))
                        {
                            PrintThroughDriver.SendStringToPrinter(MySql_class.Instance.Konfiguracija["POSPrinterName"], output);
                            return true;
                        }
                    }

                }

            }
            catch (Exception)
            {
                return false;
            }

            return false;
        }


        public static bool FindKardVaziDana(ref Racun zatvoriRacun)
        {
            try
            {
                DataTable dt = new DataTable();
                MySql_class.FillDataTable(dt, "sp_FindKardDana", zatvoriRacun.Barkod);
                if (dt.Rows.Count == 0)
                    return false;
                int vaziDana = int.Parse(dt.Rows[0]["VaziDana"].ToString().Trim());
                DateTime vaziDo = DateTime.Parse(dt.Rows[0]["VaziDo"].ToString().Trim());
                if (vaziDana > 0 && vaziDo != null)
                    zatvoriRacun.DatumUlaza = vaziDo;
                else
                    return false;

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static bool POSpromet(DataTable dt, DateTime datumOd, DateTime datumDo)
        {
            try
            {
                if (!MySql_class.Instance.IsPOSPrinterInstalled)
                    return false;

                string imePrintera = MySql_class.Instance.IsPOSPrinterName;
                Print printanje = new Print();

                if (printanje.PrinterSpreman(imePrintera))                
                {
                    string output = printanje.GetPrintStringPOSpromet(dt, datumOd, datumDo);
                    if (!String.IsNullOrEmpty(output))
                    {
                        PrintThroughDriver.SendStringToPrinter(MySql_class.Instance.Konfiguracija["POSPrinterName"], output);
                        return true;
                    }
                }

            }
            catch (Exception)
            {
                return false;
            }

            return false;
        }

        public static bool TermalPromet(DataTable dt, DateTime datumOd, DateTime datumDo, ref PosPrinter m_Printer)
        {
                    try
                    {
                        if (m_Printer.CapRecPresent)
                        {
                            //Batch processing mode
                            m_Printer.TransactionPrint(PrinterStation.Receipt
                                , PrinterTransactionControl.Transaction);

                            m_Printer.PrintNormal(PrinterStation.Receipt, MySql_class.Instance.Konfiguracija["NazivUstanove"] + "\n");
                            m_Printer.PrintNormal(PrinterStation.Receipt, MySql_class.Instance.Konfiguracija["AdresaUstanove"] + "\n");
                            m_Printer.PrintNormal(PrinterStation.Receipt, MySql_class.Instance.Konfiguracija["PDVBroj"] + "\n\n\n");

                            //Make 5mm speces
                            //m_Printer.PrintNormal(PrinterStation.Receipt, "\u001b|500uF");

                            m_Printer.PrintNormal(PrinterStation.Receipt, "   Rekapitulacija blagajne za period: \n");
                            m_Printer.PrintNormal(PrinterStation.Receipt, "        " + datumOd.ToShortDateString() + " - " + datumDo.ToShortDateString() + "\n\n\n");

                            m_Printer.PrintNormal(PrinterStation.Receipt, "----------------------------------------\n");
                            m_Printer.PrintNormal(PrinterStation.Receipt, "StopaPDV%    -    IznosPDV    -    Iznos\n");
                            m_Printer.PrintNormal(PrinterStation.Receipt, "----------------------------------------\n");
                            m_Printer.PrintNormal(PrinterStation.Receipt, dt.Rows[0]["StopaPDV"].ToString() + "     " + dt.Rows[0]["IznosPDV"].ToString() + "     " + dt.Rows[0]["Iznos"].ToString() + "\n");
                            m_Printer.PrintNormal(PrinterStation.Receipt, "----------------------------------------\n\n\n");

                            m_Printer.PrintNormal(PrinterStation.Receipt, "Potpis operatera________________\n\n");
                            m_Printer.PrintNormal(PrinterStation.Receipt, "Novac preuzeo___________________\n\n");

                            m_Printer.PrintNormal(PrinterStation.Receipt, "------------------------------------------\n");
                            m_Printer.PrintNormal(PrinterStation.Receipt, "Vrijeme stampe: " + DateTime.Now.ToString() + "\n");
                            m_Printer.PrintNormal(PrinterStation.Receipt, "Operater: " + dt.Rows[0]["Korisnik"].ToString() + "\n");
                            m_Printer.PrintNormal(PrinterStation.Receipt, "Komentar:" + "\n\n\n");

                            //rezac
                            m_Printer.PrintNormal(PrinterStation.Receipt, "\u001b|fP");
                            //print all the buffer data. and exit the batch processing mode.
                            m_Printer.TransactionPrint(PrinterStation.Receipt
                                , PrinterTransactionControl.Normal);

                            return true;
                        }
                        else
                            return false;

                    }
                    catch (Exception ex)
                    {
                        System.Windows.Forms.MessageBox.Show(ex.Message);
                        return false;
                    }

        }
    }
}
