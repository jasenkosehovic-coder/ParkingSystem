/*
SQLyog Enterprise - MySQL GUI v8.1 
MySQL - 5.7.4-m14-log : Database - parking
*********************************************************************
*/

/*!40101 SET NAMES utf8 */;

/*!40101 SET SQL_MODE=''*/;

/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;

CREATE DATABASE /*!32312 IF NOT EXISTS*/`parking` /*!40100 DEFAULT CHARACTER SET utf8 */;

USE `parking`;

/*Table structure for table `evidencijaprijava` */

DROP TABLE IF EXISTS `evidencijaprijava`;

CREATE TABLE `evidencijaprijava` (
  `ID` int(11) NOT NULL AUTO_INCREMENT,
  `OperaterID` int(11) DEFAULT NULL,
  `VrijemePrijave` timestamp NULL DEFAULT NULL,
  `VrijemeOdjave` timestamp NULL DEFAULT NULL,
  PRIMARY KEY (`ID`),
  KEY `FK_evidencijaprijava` (`OperaterID`),
  CONSTRAINT `FK_evidencijaprijava` FOREIGN KEY (`OperaterID`) REFERENCES `operater` (`ID`)
) ENGINE=InnoDB AUTO_INCREMENT=306 DEFAULT CHARSET=utf8;

/*Table structure for table `kartice` */

DROP TABLE IF EXISTS `kartice`;

CREATE TABLE `kartice` (
  `ID` int(11) NOT NULL AUTO_INCREMENT,
  `Barkod` varchar(20) NOT NULL,
  `VaziDo` datetime DEFAULT NULL,
  `Tablice` varchar(20) DEFAULT NULL,
  `Datum` datetime DEFAULT NULL,
  `VaziDana` int(11) DEFAULT '0',
  `OperaterID` int(11) DEFAULT NULL,
  `Aktivna` tinyint(1) DEFAULT NULL,
  `ModifikatorID` int(11) DEFAULT NULL,
  `VrijemeModifikacije` timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`ID`),
  KEY `FK_kartice` (`OperaterID`),
  KEY `FK_kartice2` (`ModifikatorID`),
  CONSTRAINT `FK_kartice2` FOREIGN KEY (`ModifikatorID`) REFERENCES `operater` (`ID`),
  CONSTRAINT `FK_kartice` FOREIGN KEY (`OperaterID`) REFERENCES `operater` (`ID`)
) ENGINE=InnoDB AUTO_INCREMENT=587 DEFAULT CHARSET=utf8;

/*Table structure for table `konfiguracija` */

DROP TABLE IF EXISTS `konfiguracija`;

CREATE TABLE `konfiguracija` (
  `Name` varchar(30) DEFAULT NULL,
  `Value` varchar(50) DEFAULT NULL
) ENGINE=MyISAM DEFAULT CHARSET=utf8;

/*Table structure for table `operater` */

DROP TABLE IF EXISTS `operater`;

CREATE TABLE `operater` (
  `ID` int(11) NOT NULL AUTO_INCREMENT,
  `Ime` varchar(50) DEFAULT NULL,
  `Prezime` varchar(50) DEFAULT NULL,
  `Korisnik` varchar(20) NOT NULL,
  `Lozinka` varchar(20) NOT NULL,
  `Admin` tinyint(1) NOT NULL DEFAULT '0',
  `Aktivan` tinyint(1) NOT NULL DEFAULT '0',
  `Prijavljen` tinyint(1) DEFAULT '0',
  `VrijemePrijave` datetime DEFAULT NULL,
  `VrijemeOdjave` datetime DEFAULT NULL,
  `VrijemeKreiranja` datetime DEFAULT NULL,
  `VrijemeModifikacije` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`ID`)
) ENGINE=InnoDB AUTO_INCREMENT=10 DEFAULT CHARSET=utf8;

/*Table structure for table `racun` */

DROP TABLE IF EXISTS `racun`;

CREATE TABLE `racun` (
  `ID` int(11) NOT NULL AUTO_INCREMENT,
  `Barkod` varchar(20) NOT NULL,
  `DatumUlaska` datetime DEFAULT NULL,
  `DatumIzlaska` datetime DEFAULT NULL,
  `BrojSati` decimal(12,2) DEFAULT NULL,
  `Cijena` decimal(12,2) DEFAULT NULL,
  `Iznos` decimal(12,2) DEFAULT NULL,
  `StopaPDV` decimal(12,2) DEFAULT NULL,
  `IznosPDV` decimal(12,2) DEFAULT NULL,
  `OperaterID` int(11) DEFAULT NULL,
  `Isprintan` tinyint(1) DEFAULT '0',
  `Storniran` tinyint(1) DEFAULT '0',
  `Zakljucen` tinyint(1) DEFAULT '0',
  `ZatvorenDan` tinyint(1) DEFAULT '0',
  `Kartica` tinyint(1) DEFAULT '0',
  `Fiskaliziran` tinyint(1) DEFAULT '0',
  `BrojFiskalni` int(11) DEFAULT NULL,
  `BrojReklamirani` int(11) DEFAULT NULL,
  `FiskalniDatum` datetime DEFAULT NULL,
  `Komentar` varchar(100) DEFAULT NULL,
  `ModifikatorID` int(11) DEFAULT NULL,
  `VrijemeModifikacije` timestamp NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`ID`,`Barkod`),
  KEY `FK_Racuni_KreatorID` (`OperaterID`),
  KEY `IX_ID` (`ID`),
  KEY `IX_Lock` (`DatumUlaska`),
  KEY `FK_racun2` (`ModifikatorID`),
  CONSTRAINT `FK_racun2` FOREIGN KEY (`ModifikatorID`) REFERENCES `operater` (`ID`),
  CONSTRAINT `FK_racun` FOREIGN KEY (`OperaterID`) REFERENCES `operater` (`ID`)
) ENGINE=InnoDB AUTO_INCREMENT=8441 DEFAULT CHARSET=utf8;

/*Table structure for table `ulazizlaz` */

DROP TABLE IF EXISTS `ulazizlaz`;

CREATE TABLE `ulazizlaz` (
  `ID` int(11) NOT NULL AUTO_INCREMENT,
  `Ulaz` int(11) DEFAULT '0',
  `Izlaz` int(11) DEFAULT '0',
  `Otvaranje` int(11) DEFAULT '0',
  `Zatvaranje` int(11) DEFAULT '0',
  `Vrijeme` datetime DEFAULT NULL,
  `OperaterID` int(11) DEFAULT NULL,
  PRIMARY KEY (`ID`),
  KEY `FK_ulazizlaz` (`OperaterID`),
  CONSTRAINT `FK_ulazizlaz` FOREIGN KEY (`OperaterID`) REFERENCES `operater` (`ID`)
) ENGINE=InnoDB AUTO_INCREMENT=9767 DEFAULT CHARSET=utf8;

/* Procedure structure for procedure `sp_DeleteKartica` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_DeleteKartica` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_DeleteKartica`(IN pBarkod varchar(100), in pModifikatorID int)
BEGIN
  Update Kartice 
 set Aktivna = FALSE,
 ModifikatorID = pModifikatorID,
VrijemeModifikacije = CURRENT_TIMESTAMP()
where Barkod = pBarkod;
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_FindKard` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_FindKard` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_FindKard`(in pUslov VARCHAR(20))
BEGIN
select * from Kartice
where (Barkod = pUslov and Aktivna = true) and (VaziDo is null or VaziDo > CURRENT_TIMESTAMP);
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_FindKardDana` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_FindKardDana` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_FindKardDana`(IN pUslov VARCHAR(20))
BEGIN
SELECT * FROM Kartice
WHERE Barkod = pUslov AND Aktivna = TRUE and VaziDana > 0;
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_InsertKartica` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_InsertKartica` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_InsertKartica`(IN pBarkod varchar(20), in pVaziDo datetime,  IN pTablice VARCHAR(20), IN pOperaterID int)
BEGIN
  INSERT
  INTO Kartice 
  (
  Barkod,
  VaziDo,
  Tablice,
  Datum,
  OperaterID,
  Aktivna,
  VrijemeModifikacije
  )
  VALUES 
  (
  pBarkod,
  pVaziDo,
  pTablice,
  CURRENT_timestamp  (),
  pOperaterID,
  true,
  CURRENT_TIMESTAMP ()
  );
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_InsertKarticaDana` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_InsertKarticaDana` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_InsertKarticaDana`(IN pBarkod varchar(20), in pVaziDana int,  IN pTablice VARCHAR(20), IN pOperaterID int)
BEGIN
  INSERT
  INTO Kartice 
  (
  Barkod,
  VaziDana,
  Tablice,
  Datum,
  OperaterID,
  Aktivna,
  VrijemeModifikacije
  )
  VALUES 
  (
  pBarkod,
  pVaziDana,
  pTablice,
  null,
  pOperaterID,
  true,
  CURRENT_TIMESTAMP ()
  );
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_InsertKomentar` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_InsertKomentar` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_InsertKomentar`(IN pKomentar varchar(100), in pID int)
BEGIN
  Update Racun 
 set Komentar = pKomentar,
VrijemeModifikacije = CURRENT_TIMESTAMP()
where ID = pID;
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_InsertNoviOperater` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_InsertNoviOperater` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_InsertNoviOperater`(IN pIme varchar(20), IN pPrezime VARCHAR(20), IN pKorisnik VARCHAR(10), IN pLozinka VARCHAR(10), IN pAdmin INT, IN pAktivan INT)
BEGIN
  INSERT
  INTO Operater 
  (
  Ime,
  Prezime,
  Korisnik,
  Lozinka,
  Admin,
  Aktivan,
  VrijemeKreiranja
  )
  VALUES 
  (
  pIme,
  pPrezime,
  pKorisnik,
  pLozinka,
  pAdmin,
  pAktivan,
  CURRENT_TIMESTAMP ()
  );
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_InsertNoviRacun` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_InsertNoviRacun` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_InsertNoviRacun`(IN pBarkod varchar(20), IN pIsprintan INT, IN pOperaterID int, in pKartica int)
BEGIN
  INSERT
  INTO Racun 
  (
  Barkod,
  Isprintan,
  OperaterID,
  DatumUlaska,
  VrijemeModifikacije,
  Kartica
  )
  VALUES 
  (
  pBarkod,
  False,
  pOperaterID,
  CURRENT_TIMESTAMP (),
  CURRENT_TIMESTAMP (),
  pKartica
  );
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_InsertOtvaranjeZatvaranje` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_InsertOtvaranjeZatvaranje` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_InsertOtvaranjeZatvaranje`(in pUlaz int, IN pIzlaz INT, IN pOtvaranje INT, IN pZatvaranje INT, in pID int)
BEGIN
  INSERT
  INTO UlazIzlaz
  (
  Ulaz,
  Izlaz,
  Otvaranje,
  Zatvaranje,
  Vrijeme,
  OperaterID
  )
  VALUES 
  (
  pUlaz,
  pIzlaz,
  pOtvaranje,
  pZatvaranje,
  CURRENT_TIMESTAMP (),
  pID
  );
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_InsertStornoRacun` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_InsertStornoRacun` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_InsertStornoRacun`(IN pBarkod VARCHAR(20),
IN pDatumUlaska DATETIME, IN pDatumIzlaska DATETIME, IN pBrojSati DECIMAL(12,2), IN pIznos DECIMAL(12,2), 
IN pModifikator INT, IN pCijena DECIMAL(12,2), IN pStopaPDV DECIMAL(12,2), IN pIznosPDV DECIMAL(12,2))
BEGIN
  INSERT
  INTO Racun 
  (
  Barkod,
  Isprintan,
  OperaterID,
  Kartica,
  DatumUlaska,
  VrijemeModifikacije,
  DatumIzlaska,
  BrojSati,
  Iznos,
  Zakljucen,
  ModifikatorID,
  Cijena,
  StopaPDV,
  IznosPDV,
  Storniran
  )
  VALUES 
  (
  pBarkod,
  true,
  pModifikator,
  False,
  pDatumUlaska,
  CURRENT_TIMESTAMP (),
  pDatumIzlaska,
  pBrojSati,
  pIznos,
  True,
  pModifikator,
  pCijena,
  pStopaPDV,
  pIznosPDV,
  true
  );
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_IsprintanSave` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_IsprintanSave` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_IsprintanSave`(in pID int)
BEGIN
  Update Racun 
 set Isprintan = true,
 VrijemeModifikacije = CURRENT_TIMESTAMP()
where ID = pID;
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_KarticaVaziDana` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_KarticaVaziDana` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_KarticaVaziDana`(IN pBarkod varchar(20), in pModifikatorID int, in pVaziDana int)
BEGIN
  Update Kartice 
 set Datum = CURRENT_TIMESTAMP(),
 VaziDo  = DATE_ADD(CURRENT_TIMESTAMP(), INTERVAL pVaziDana day),
 ModifikatorID = pModifikatorID,
VrijemeModifikacije = CURRENT_TIMESTAMP()
where Barkod = pBarkod and Aktivna = true;
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_KonfiguracijaUpdate` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_KonfiguracijaUpdate` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_KonfiguracijaUpdate`(IN pName varchar(50), in pValue VARCHAR(50))
BEGIN
  Update Konfiguracija 
 set VALUE = pValue
where Name = pName;
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_Konfiguracija_SelAll` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_Konfiguracija_SelAll` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_Konfiguracija_SelAll`()
BEGIN
  SELECT
    *
  FROM
    Konfiguracija;
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_LogOutKorisnik` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_LogOutKorisnik` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_LogOutKorisnik`(IN pId INT)
BEGIN
  UPDATE
    Operater
  SET
    Prijavljen = 0, VrijemeOdjave = current_timestamp()
  WHERE
    ID = pId;
    INSERT INTO EvidencijaPrijava (OperaterID, VrijemeOdjave) VALUES (pID, CURRENT_TIMESTAMP ());
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_OperaterUpdate` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_OperaterUpdate` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_OperaterUpdate`(in pID int, IN pIme varchar(20), IN pPrezime VARCHAR(20), IN pKorisnik VARCHAR(10), IN pLozinka VARCHAR(10), in pAdmin int, in pAktivan int)
BEGIN
  
  Update Operater 
 set 
  Ime = pIme,
 Prezime = pPrezime,
 Korisnik = pKorisnik,
 Lozinka = pLozinka,
 Admin = pAdmin,
 Aktivan = pAktivan,
 VrijemeModifikacije = CURRENT_TIMESTAMP()
where ID = pID;
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_OtvorenoUlaza` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_OtvorenoUlaza` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_OtvorenoUlaza`()
BEGIN
SELECT CHAR_LENGTH(Barkod) AS Vrsta, COUNT(*) AS Broj FROM Racun WHERE Zakljucen = 0 AND (CHAR_LENGTH(Barkod) = 8 OR CHAR_LENGTH(Barkod) = 10 OR CHAR_LENGTH(Barkod) = 12) 
GROUP BY CHAR_LENGTH(Barkod);
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_POSPrintRacunByBroj` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_POSPrintRacunByBroj` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_POSPrintRacunByBroj`(in pUslov int)
BEGIN
select * from Racun
WHERE ID = pUslov AND Storniran = FALSE AND Zakljucen = true;
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_PregledEvidencije` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_PregledEvidencije` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_PregledEvidencije`(IN odDatuma DATE, doDatuma DATE)
BEGIN
SELECT E.ID, O.Korisnik as 'Operater', E.VrijemePrijave, E.VrijemeOdjave
FROM EvidencijaPrijava E INNER JOIN Operater O ON E.OperaterID = O.ID 
WHERE (DATE(E.VrijemePrijave) BETWEEN odDatuma AND doDatuma) or (DATE(E.VrijemeOdjave) BETWEEN odDatuma AND doDatuma)
ORDER BY ID;
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_PregledKartica` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_PregledKartica` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_PregledKartica`(IN odDatuma DATE, doDatuma DATE)
BEGIN
SELECT K.ID, Barkod, VaziDo, Tablice, Datum, datediff(VaziDo,Datum) as 'VaziDana', O.Korisnik AS 'Operater', Aktivna
FROM Kartice K INNER JOIN Operater O ON K.OperaterID = O.ID 
where VaziDana = 0 and (date(VaziDo) between odDatuma and doDatuma)
ORDER BY K.ID DESC;
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_PregledKarticaAktivne` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_PregledKarticaAktivne` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_PregledKarticaAktivne`(IN odDatuma DATE, doDatuma DATE)
BEGIN
SELECT K.ID, Barkod, VaziDo, Tablice, Datum, DATEDIFF(VaziDo,Datum) as 'VaziDana', O.Korisnik AS 'Operater', Aktivna
FROM Kartice K INNER JOIN Operater O ON K.OperaterID = O.ID 
where VaziDana = 0 AND Aktivna = 1 AND (date(VaziDo) BETWEEN odDatuma AND doDatuma)
ORDER BY K.ID DESC;
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_PregledKarticeDana` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_PregledKarticeDana` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_PregledKarticeDana`(IN odDatuma DATE, doDatuma DATE)
BEGIN
SELECT K.ID, Barkod, VaziDo, Tablice, Datum, VaziDana, O.Korisnik AS 'Operater', Aktivna
FROM Kartice K INNER JOIN Operater O ON K.OperaterID = O.ID 
where VaziDana <> 0
ORDER BY K.ID DESC;
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_PregledKarticeDanaAktivne` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_PregledKarticeDanaAktivne` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_PregledKarticeDanaAktivne`(IN odDatuma DATE, doDatuma DATE)
BEGIN
SELECT K.ID, Barkod, VaziDo, Tablice, Datum, VaziDana, O.Korisnik AS 'Operater', Aktivna
FROM Kartice K INNER JOIN Operater O ON K.OperaterID = O.ID 
where VaziDana <> 0 AND Aktivna = 1
ORDER BY K.ID DESC;
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_PregledKorisnika` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_PregledKorisnika` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_PregledKorisnika`()
BEGIN
  SELECT
    *
  FROM
    Operater;
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_PregledPrometa` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_PregledPrometa` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_PregledPrometa`(in odDatuma date, doDatuma date)
BEGIN
SELECT R.ID, R.Barkod, R.DatumUlaska, R.DatumIzlaska, R.BrojSati, R.Cijena, R.Iznos, R.StopaPDV, R.IznosPDV, O.Korisnik, R.Komentar, R.Kartica
FROM Racun R INNER JOIN Operater O ON R.ModifikatorID = O.ID 
WHERE Iznos <> 0 and DATE(DatumIzlaska) BETWEEN odDatuma AND doDatuma
ORDER BY ID;
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_PregledPrometaByRacun` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_PregledPrometaByRacun` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_PregledPrometaByRacun`(in odDatuma date, doDatuma date)
BEGIN
select R.ID, R.Barkod, R.DatumUlaska, R.DatumIzlaska, R.BrojSati, R.Cijena, R.Iznos, R.StopaPDV, R.IznosPDV, O.Korisnik, R.Komentar, R.Kartica
from Racun R INNER JOIN Operater O ON R.OperaterID = O.ID 
where (date(DatumIzlaska) BETWEEN odDatuma AND doDatuma) or (DATE(DatumUlaska) BETWEEN odDatuma AND doDatuma)
group by ID
ORDER BY ID;
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_PregledPrometaPOS` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_PregledPrometaPOS` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_PregledPrometaPOS`(IN odDatuma DATE, doDatuma DATE, in pID int)
BEGIN
SELECT sum(R.Iznos) as 'Iznos', sum(R.IznosPDV) as 'IznosPDV', SUM(R.BrojSati) as 'BrojSati', R.StopaPDV, O.Korisnik
FROM Racun R INNER JOIN Operater O ON R.ModifikatorID = O.ID 
WHERE (DATE(DatumIzlaska) BETWEEN odDatuma AND doDatuma) and (R.ModifikatorID = pID)
group by R.StopaPDV, O.Korisnik;
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_PregledPrometaPOSsve` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_PregledPrometaPOSsve` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_PregledPrometaPOSsve`(IN odDatuma DATE, doDatuma DATE, in pID int)
BEGIN
SELECT sum(R.Iznos) as 'Iznos', sum(R.IznosPDV) as 'IznosPDV', SUM(R.BrojSati) as 'BrojSati', R.StopaPDV, 'Korisnik'
FROM Racun R 
WHERE (DATE(DatumIzlaska) BETWEEN odDatuma AND doDatuma)
group by R.StopaPDV, 'Korisnik';
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_PregledRacuna` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_PregledRacuna` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_PregledRacuna`(in odDatuma date, doDatuma date)
BEGIN
select R.ID as 'Broj Racuna', R.Barkod, R.DatumUlaska, R.DatumIzlaska, R.BrojSati, R.Iznos, O.Korisnik AS 'Otvorio operater', 
OP.Korisnik as 'Zatvorio operater', R.Komentar, R.Zakljucen, R.Kartica, R.Isprintan, R.Storniran, R.ZatvorenDan, 
R.StopaPDV, R.IznosPDV, R.Cijena, R.Fiskaliziran, R.BrojFiskalni, R.BrojReklamirani, R.FiskalniDatum, R.VrijemeModifikacije
FROM Racun R INNER JOIN Operater O ON R.OperaterID = O.ID 
left join Operater OP on R.ModifikatorID = OP.ID
where date(R.VrijemeModifikacije) BETWEEN odDatuma AND doDatuma
GROUP BY R.ID
ORDER BY R.VrijemeModifikacije desc;
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_PregledRacunaByBarkod` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_PregledRacunaByBarkod` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_PregledRacunaByBarkod`(in pUslov VARCHAR(20))
BEGIN
SELECT R.ID AS 'Broj Racuna', R.Barkod, R.DatumUlaska, R.DatumIzlaska, R.BrojSati, R.Iznos, O.Korisnik AS 'Otvorio operater', 
OP.Korisnik AS 'Zatvorio operater', R.Komentar, R.Zakljucen, R.Kartica, R.Isprintan, R.Storniran, R.ZatvorenDan, 
R.StopaPDV, R.IznosPDV, R.Cijena, R.Fiskaliziran, R.BrojFiskalni, R.BrojReklamirani, R.FiskalniDatum, R.VrijemeModifikacije
FROM Racun R INNER JOIN Operater O ON R.OperaterID = O.ID 
LEFT JOIN Operater OP ON R.ModifikatorID = OP.ID
WHERE Barkod = pUslov
GROUP BY R.ID
ORDER BY R.VrijemeModifikacije DESC;
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_PregledRacunaByFiskBroj` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_PregledRacunaByFiskBroj` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_PregledRacunaByFiskBroj`(in pUslov VARCHAR(20))
BEGIN
SELECT R.ID AS 'Broj Racuna', R.Barkod, R.DatumUlaska, R.DatumIzlaska, R.BrojSati, R.Iznos, O.Korisnik AS 'Otvorio operater', 
OP.Korisnik AS 'Zatvorio operater', R.Komentar, R.Zakljucen, R.Kartica, R.Isprintan, R.Storniran, R.ZatvorenDan, 
R.StopaPDV, R.IznosPDV, R.Cijena, R.Fiskaliziran, R.BrojFiskalni, R.BrojReklamirani, R.FiskalniDatum, R.VrijemeModifikacije
FROM Racun R INNER JOIN Operater O ON R.OperaterID = O.ID 
LEFT JOIN Operater OP ON R.ModifikatorID = OP.ID
WHERE BrojFiskalni = pUslov
GROUP BY R.ID
ORDER BY R.VrijemeModifikacije DESC;
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_PregledRacunaByRacunBroj` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_PregledRacunaByRacunBroj` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_PregledRacunaByRacunBroj`(in pUslov VARCHAR(20))
BEGIN
SELECT R.ID AS 'Broj Racuna', R.Barkod, R.DatumUlaska, R.DatumIzlaska, R.BrojSati, R.Iznos, O.Korisnik AS 'Otvorio operater', 
OP.Korisnik AS 'Zatvorio operater', R.Komentar, R.Zakljucen, R.Kartica, R.Isprintan, R.Storniran, R.ZatvorenDan, 
R.StopaPDV, R.IznosPDV, R.Cijena, R.Fiskaliziran, R.BrojFiskalni, R.BrojReklamirani, R.FiskalniDatum, R.VrijemeModifikacije
FROM Racun R INNER JOIN Operater O ON R.OperaterID = O.ID 
LEFT JOIN Operater OP ON R.ModifikatorID = OP.ID
WHERE R.ID = pUslov
GROUP BY R.ID
ORDER BY R.VrijemeModifikacije DESC;
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_PregledUlazIzlaz` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_PregledUlazIzlaz` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_PregledUlazIzlaz`(IN odDatuma DATE, doDatuma DATE)
BEGIN
SELECT U.ID, Ulaz, Izlaz, Otvaranje, Zatvaranje, Vrijeme, O.Korisnik AS 'Operater'
FROM UlazIzlaz U INNER JOIN Operater O ON U.OperaterID = O.ID 
WHERE DATE(Vrijeme) BETWEEN odDatuma AND doDatuma
ORDER BY ID;
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_Promet` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_Promet` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_Promet`(IN odDatuma DATE, doDatuma DATE)
BEGIN
SELECT sum(Iznos)
FROM Racun
WHERE DATE(DatumIzlaska) BETWEEN odDatuma AND doDatuma;
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_SetAutobusCijena` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_SetAutobusCijena` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_SetAutobusCijena`()
BEGIN
DECLARE pAutobusCijena, pAutobusDan varchar(12);
SELECT VALUE FROM Konfiguracija WHERE NAME = 'AutobusCijena' INTO pAutobusCijena;
SELECT VALUE FROM Konfiguracija WHERE NAME = 'AutobusDan' INTO pAutobusDan;
UPDATE Konfiguracija SET VALUE = pAutobusCijena WHERE NAME = 'CijenaSata';
UPDATE Konfiguracija SET VALUE = pAutobusDan WHERE NAME = 'DnevnaKarta';
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_SetAutoCijena` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_SetAutoCijena` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_SetAutoCijena`()
BEGIN
DECLARE pAutoCijena, pAutoDan VARCHAR(12);
SELECT VALUE FROM Konfiguracija WHERE NAME = 'AutoCijena' into pAutoCijena;
SELECT VALUE FROM Konfiguracija WHERE NAME = 'AutoDan' into pAutoDan;
UPDATE Konfiguracija SET VALUE = pAutoCijena WHERE NAME = 'CijenaSata';
UPDATE Konfiguracija SET VALUE = pAutoDan WHERE NAME = 'DnevnaKarta';
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_StorniranSave` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_StorniranSave` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_StorniranSave`(in pID int)
BEGIN
  Update Racun 
 set Storniran = true,
 VrijemeModifikacije = CURRENT_TIMESTAMP()
where ID = pID;
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_ValidateKorisnik` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_ValidateKorisnik` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_ValidateKorisnik`(IN pKorisnickoIme VARCHAR (10), IN pLozinka VARCHAR (8), OUT pId INT, OUT pPrijavljen INT, out pAdmin int)
BEGIN
  SET pPrijavljen = 0;
  SET pId = 0;
  set pAdmin = 0;
  
  SELECT
    Prijavljen, ID, Admin
  FROM
    Operater
  WHERE
    Korisnik = pKorisnickoIme AND Lozinka = pLozinka and Aktivan = 1
  INTO
    pPrijavljen, pId, pAdmin;
  IF pId <> 0 THEN
    UPDATE
      Operater
    SET
      Prijavljen = 1, VrijemePrijave = current_timestamp()
    WHERE
      ID = pId;
      insert into EvidencijaPrijava (OperaterID, VrijemePrijave) VALUES (pID, CURRENT_TIMESTAMP());
  ELSEIF pPrijavljen = 1 AND pId <> 0 THEN
    SET pPrijavljen = 1;
  ELSE
    SET pId = -1;
  END IF;
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_ZakljucenjeDana` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_ZakljucenjeDana` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_ZakljucenjeDana`()
BEGIN
  Update Racun
 set ZatvorenDan = true
where Zakljucen = true and DatumIzlaska <= CURRENT_Timestamp ();
UPDATE Kartice
set Aktivna = false
where VaziDo <= CURRENT_TIMESTAMP ();
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_ZakljuciRacun` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_ZakljuciRacun` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_ZakljuciRacun`(in pID int, in pDatumIzlaska datetime, in pBrojSati decimal(12,2), 
in pIznos decimal(12,2), in pZakljucen int, in pModifikator int, in pIsprintan int, in pCijena decimal(12,2), in pStopaPDV decimal(12,2), in pIznosPDV decimal(12,2))
BEGIN
  Update Racun 
 set 
 DatumIzlaska = pDatumIzlaska,
 BrojSati = pBrojSati,
 Iznos = pIznos,
 Zakljucen = pZakljucen,
 ModifikatorID = pModifikator,
 VrijemeModifikacije = CURRENT_TIMESTAMP(),
 Isprintan = pIsprintan,
 Cijena = pCijena,
 StopaPDV = pStopaPDV,
 IznosPDV = pIznosPDV
 
where ID = pID;
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_ZatvoriRacunByBarkod` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_ZatvoriRacunByBarkod` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_ZatvoriRacunByBarkod`(in pUslov VARCHAR(20))
BEGIN
SELECT * FROM Racun
WHERE Barkod = pUslov AND Storniran = FALSE AND Zakljucen = FALSE AND Fiskaliziran = FALSE;
END */$$
DELIMITER ;

/* Procedure structure for procedure `sp_ZatvoriRacunByBroj` */

/*!50003 DROP PROCEDURE IF EXISTS  `sp_ZatvoriRacunByBroj` */;

DELIMITER $$

/*!50003 CREATE DEFINER=`is_parking`@`%` PROCEDURE `sp_ZatvoriRacunByBroj`(in pUslov VARCHAR(20))
BEGIN
select * from Racun
where ID = pUslov and Storniran = false and Zakljucen = false and Fiskaliziran = false;
END */$$
DELIMITER ;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
