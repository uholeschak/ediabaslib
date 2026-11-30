using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts.Vehicle;
using BMW.Rheingold.CoreFramework.DatabaseProvider;
using System;
using System.Collections.Generic;

namespace BMW.Authoring.Vehicle
{
    internal static class VehicleUtilities
    {
        public static FehlergruppeWert GetFehlergruppeWert(int faultGroupNumber)
        {
            if (Enum.IsDefined(typeof(FehlergruppeWert), faultGroupNumber))
            {
                return (FehlergruppeWert)faultGroupNumber;
            }
            Log.Warning(Log.CurrentMethod(), $"Unknown fault group number: {faultGroupNumber}");
            return FehlergruppeWert.None;
        }

        public static FehlerklasseWert GetFehlerklasseWert(int faultClass)
        {
            switch (faultClass)
            {
                case 1:
                    return FehlerklasseWert.Funktionszustandsfehler;
                case 2:
                    return FehlerklasseWert.Zustandsanzeige;
                case 3:
                    return FehlerklasseWert.Konfigurationsfehler;
                case 4:
                    return FehlerklasseWert.InbetriebnahmeUndKalibrierfehler;
                case 5:
                    return FehlerklasseWert.EcuHardwarefehler;
                case 6:
                    return FehlerklasseWert.EcuSoftwarefehler;
                case 7:
                    return FehlerklasseWert.ElektrischeDiagnoseUndSpannungsversorgung;
                case 8:
                    return FehlerklasseWert.PlausibilitätUndFunktionaleDiagnose;
                case 9:
                    return FehlerklasseWert.BusdiagnosePhysikalisch;
                case 10:
                    return FehlerklasseWert.SubBusFehler;
                case 11:
                    return FehlerklasseWert.BotschaftsTimeOut;
                case 12:
                    return FehlerklasseWert.KundenFehlbedienung;
                case 13:
                    return FehlerklasseWert.UmwelteinflüsseUndSystemgrenzen;
                case 14:
                    return FehlerklasseWert.Infrastruktureinflüsse;
                case 15:
                    return FehlerklasseWert.SignalUngültigOderUndefiniert;
                case 16:
                    return FehlerklasseWert.BotschaftsCrcOderAlive;
                default:
                    return FehlerklasseWert.KeineFehlerklasse;
            }
        }

        public static List<CemResult> MapCemResults(List<CEMResult> sourceItemsList)
        {
            List<CemResult> list = new List<CemResult>();
            if (sourceItemsList == null)
            {
                return list;
            }
            foreach (CEMResult sourceItems in sourceItemsList)
            {
                CemResult cemResult = new CemResult();
                cemResult.STAT_CEM_MAPPING_ID = sourceItems.STAT_CEM_MAPPING_ID;
                cemResult.STAT_CEM_MAPPING_ID_TEXT = sourceItems.STAT_CEM_MAPPING_ID_TEXT;
                cemResult.STAT_CEM_ZEITSTEMPEL = sourceItems.STAT_CEM_ZEITSTEMPEL;
                cemResult.STAT_CEM_ZEITSTEMPEL_MS = sourceItems.STAT_CEM_ZEITSTEMPEL_MS;
                cemResult.STAT_CEM_QUALITY = sourceItems.STAT_CEM_QUALITY;
                cemResult.STAT_CEM_QUALITY_TEXT = sourceItems.STAT_CEM_QUALITY_TEXT;
                cemResult.STAT_CEM_INCOMING_TIME = sourceItems.STAT_CEM_INCOMING_TIME;
                cemResult.STAT_CEM_INCOMING_TIME_MS = sourceItems.STAT_CEM_INCOMING_TIME_MS;
                cemResult.STAT_CEM_INCOMING_TIME_QUALITY = sourceItems.STAT_CEM_INCOMING_TIME_QUALITY;
                cemResult.STAT_CEM_INCOMING_TIME_QUALITY_TEXT = sourceItems.STAT_CEM_INCOMING_TIME_QUALITY_TEXT;
                cemResult.STAT_CEM_ACTIVE_STATE_HEX = sourceItems.STAT_CEM_ACTIVE_STATE_HEX;
                cemResult.STAT_CEM_ACTIVE_STATE_BIT_0 = sourceItems.STAT_CEM_ACTIVE_STATE_BIT_0;
                cemResult.STAT_CEM_ACTIVE_STATE_BIT_2 = sourceItems.STAT_CEM_ACTIVE_STATE_BIT_2;
                cemResult.STAT_CEM_ACTIVE_STATE_BIT_3 = sourceItems.STAT_CEM_ACTIVE_STATE_BIT_3;
                cemResult.STAT_CEM_ACTIVE_STATE_BIT_7 = sourceItems.STAT_CEM_ACTIVE_STATE_BIT_7;
                cemResult.STAT_CEM_MESSAGE_TYPE_HEX = sourceItems.STAT_CEM_MESSAGE_TYPE_HEX;
                cemResult.STAT_CEM_MESSAGE_TYPE_TEXT = sourceItems.STAT_CEM_MESSAGE_TYPE_TEXT;
                cemResult.STAT_CEM_ADRESSE_SG_HEX = sourceItems.STAT_CEM_ADRESSE_SG_HEX;
                cemResult.STAT_CEM_SGBD_INDEX_HEX = sourceItems.STAT_CEM_SGBD_INDEX_HEX;
                cemResult.STAT_CEM_MELDUNG_NR_HEX = sourceItems.STAT_CEM_MELDUNG_NR_HEX;
                cemResult.STAT_CEM_MELDUNG_TEXT = sourceItems.STAT_CEM_MELDUNG_TEXT;
                cemResult.STAT_CEM_CURRENT_WUC_WERT = sourceItems.STAT_CEM_CURRENT_WUC_WERT;
                cemResult.STAT_CEM_CURRENT_TRIP_WERT = sourceItems.STAT_CEM_CURRENT_TRIP_WERT;
                cemResult.STAT_SYSKONTEXT_TIMESTAMP_WERT = sourceItems.STAT_SYSKONTEXT_TIMESTAMP_WERT;
                cemResult.STAT_SYSKONTEXT_UTC_YEAR_WERT = sourceItems.STAT_SYSKONTEXT_UTC_YEAR_WERT;
                cemResult.STAT_SYSKONTEXT_UTC_MONTH_WERT = sourceItems.STAT_SYSKONTEXT_UTC_MONTH_WERT;
                cemResult.STAT_SYSKONTEXT_UTC_DAY_WERT = sourceItems.STAT_SYSKONTEXT_UTC_DAY_WERT;
                cemResult.STAT_SYSKONTEXT_UTC_HOUR_WERT = sourceItems.STAT_SYSKONTEXT_UTC_HOUR_WERT;
                cemResult.STAT_SYSKONTEXT_UTC_MINUTE_WERT = sourceItems.STAT_SYSKONTEXT_UTC_MINUTE_WERT;
                cemResult.STAT_SYSKONTEXT_UTC_SECOND_WERT = sourceItems.STAT_SYSKONTEXT_UTC_SECOND_WERT;
                cemResult.STAT_SYSKONTEXT_TIMEZONE_WERT = sourceItems.STAT_SYSKONTEXT_TIMEZONE_WERT;
                cemResult.STAT_SYSKONTEXT_DAYLIGHTSAVINGOFFSET_WERT = sourceItems.STAT_SYSKONTEXT_DAYLIGHTSAVINGOFFSET_WERT;
                cemResult.STAT_SYSKONTEXT_UTC_QUALIFIER_WERT = sourceItems.STAT_SYSKONTEXT_UTC_QUALIFIER_WERT;
                cemResult.STAT_SYSKONTEXT_TIMESTAMP_S_WAKEUP_WERT = sourceItems.STAT_SYSKONTEXT_TIMESTAMP_S_WAKEUP_WERT;
                cemResult.STAT_SYSKONTEXT_VOLTAGE12V_MIN_WERT = sourceItems.STAT_SYSKONTEXT_VOLTAGE12V_MIN_WERT;
                cemResult.STAT_SYSKONTEXT_VOLTAGE12V_MAX_WERT = sourceItems.STAT_SYSKONTEXT_VOLTAGE12V_MAX_WERT;
                cemResult.STAT_SYSKONTEXT_AMBIENT_TEMPERATURE_WERT = sourceItems.STAT_SYSKONTEXT_AMBIENT_TEMPERATURE_WERT;
                cemResult.STAT_SYSKONTEXT_MILEAGESUPREME_WERT = sourceItems.STAT_SYSKONTEXT_MILEAGESUPREME_WERT;
                cemResult.STAT_SYSKONTEXT_MILEAGESUPREME_IN_SYNC_WERT = sourceItems.STAT_SYSKONTEXT_MILEAGESUPREME_IN_SYNC_WERT;
                cemResult.STAT_SYSKONTEXT_VEHICLESPEED_MIN_WERT = sourceItems.STAT_SYSKONTEXT_VEHICLESPEED_MIN_WERT;
                cemResult.STAT_SYSKONTEXT_VEHICLESPEED_MAX_WERT = sourceItems.STAT_SYSKONTEXT_VEHICLESPEED_MAX_WERT;
                cemResult.STAT_SYSKONTEXT_PWF_MIN_WERT = sourceItems.STAT_SYSKONTEXT_PWF_MIN_WERT;
                cemResult.STAT_SYSKONTEXT_PWF_MAX_WERT = sourceItems.STAT_SYSKONTEXT_PWF_MAX_WERT;
                cemResult.STAT_SYSKONTEXT_DRIVERS_ACCOUNT_ID_CRC_WERT = sourceItems.STAT_SYSKONTEXT_DRIVERS_ACCOUNT_ID_CRC_WERT;
                cemResult.STAT_SYSKONTEXT_LONGITUDINAL_ACCEL_MIN_WERT = sourceItems.STAT_SYSKONTEXT_LONGITUDINAL_ACCEL_MIN_WERT;
                cemResult.STAT_SYSKONTEXT_LONGITUDINAL_ACCEL_MAX_WERT = sourceItems.STAT_SYSKONTEXT_LONGITUDINAL_ACCEL_MAX_WERT;
                cemResult.STAT_SYSKONTEXT_PREVPWFSTATETOCURPWF_WERT = sourceItems.STAT_SYSKONTEXT_PREVPWFSTATETOCURPWF_WERT;
                cemResult.STAT_SYSKONTEXT_TIMESTAMP_PREVPWFTOCURPWF_WERT = sourceItems.STAT_SYSKONTEXT_TIMESTAMP_PREVPWFTOCURPWF_WERT;
                cemResult.STAT_SYSKONTEXT_LINKVOLTAGE_MIN_WERT = sourceItems.STAT_SYSKONTEXT_LINKVOLTAGE_MIN_WERT;
                cemResult.STAT_SYSKONTEXT_LINKVOLTAGE_MAX_WERT = sourceItems.STAT_SYSKONTEXT_LINKVOLTAGE_MAX_WERT;
                cemResult.STAT_SYSKONTEXT_VEHICLEFUNCTIONS1_MIN_WERT = sourceItems.STAT_SYSKONTEXT_VEHICLEFUNCTIONS1_MIN_WERT;
                cemResult.STAT_SYSKONTEXT_VEHICLEFUNCTIONS1_MAX_WERT = sourceItems.STAT_SYSKONTEXT_VEHICLEFUNCTIONS1_MAX_WERT;
                cemResult.STAT_ZFS_KOMPLEX = sourceItems.STAT_ZFS_KOMPLEX;
                cemResult.JOB_STATUS = sourceItems.JOB_STATUS;
                list.Add(cemResult);
            }
            return list;
        }

        public static List<ZfsResult> MapZfsResults(List<ZFSResult> sourceItemsList)
        {
            List<ZfsResult> list = new List<ZfsResult>();
            if (sourceItemsList == null)
            {
                return list;
            }
            foreach (ZFSResult sourceItems in sourceItemsList)
            {
                ZfsResult zfsResult = new ZfsResult();
                zfsResult.STAT_DM_ADRESSE_SG = (byte)sourceItems.STAT_DM_ADRESSE_SG.GetValueOrDefault();
                zfsResult.STAT_DM_MELDUNG_NR = sourceItems.STAT_DM_MELDUNG_NR.GetValueOrDefault();
                zfsResult.STAT_DM_MELDUNG_TEXT = sourceItems.STAT_DM_MELDUNG_TEXT;
                zfsResult.STAT_DM_MELDUNG_TYP = (byte)sourceItems.STAT_DM_MELDUNG_TYP.GetValueOrDefault();
                zfsResult.STAT_DM_SGBD_INDEX = sourceItems.STAT_DM_SGBD_INDEX.GetValueOrDefault();
                zfsResult.STAT_DM_ZEITSTEMPEL = sourceItems.STAT_DM_ZEITSTEMPEL.GetValueOrDefault();
                zfsResult.STAT_DM_ZEITSTEMPEL_MS = (uint)sourceItems.STAT_DM_ZEITSTEMPEL_MS.GetValueOrDefault();
                zfsResult.STAT_DM_MESSAGE_TYPE = (byte)sourceItems.STAT_DM_MESSAGE_TYPE.GetValueOrDefault();
                zfsResult.STAT_DM_MESSAGE_TYPE_TEXT = sourceItems.STAT_DM_MESSAGE_TYPE_TEXT;
                zfsResult.STAT_DM_ACTIVE_STATE = sourceItems.STAT_DM_ACTIVE_STATE;
                zfsResult.STAT_DM_MAPPING_ID = sourceItems.STAT_DM_MAPPING_ID;
                zfsResult.STAT_DM_TS_1AS = sourceItems.STAT_DM_TS_1AS;
                zfsResult.STAT_DM_TS_1AS_MS = sourceItems.STAT_DM_TS_1AS_MS;
                zfsResult.STAT_SYSKONTEXT_DREHZAHL_KURBELWELLE_MAX_WERT = sourceItems.STAT_SYSKONTEXT_DREHZAHL_KURBELWELLE_MAX_WERT.GetValueOrDefault();
                zfsResult.STAT_SYSKONTEXT_DREHZAHL_KURBELWELLE_MIN_WERT = sourceItems.STAT_SYSKONTEXT_DREHZAHL_KURBELWELLE_MIN_WERT.GetValueOrDefault();
                zfsResult.STAT_SYSKONTEXT_GESCHWINDIGKEIT_MAX_WERT = sourceItems.STAT_SYSKONTEXT_GESCHWINDIGKEIT_MAX_WERT.GetValueOrDefault();
                zfsResult.STAT_SYSKONTEXT_GESCHWINDIGKEIT_MIN_WERT = sourceItems.STAT_SYSKONTEXT_GESCHWINDIGKEIT_MIN_WERT.GetValueOrDefault();
                zfsResult.STAT_SYSKONTEXT_SPANNUNG_MAX_WERT = sourceItems.STAT_SYSKONTEXT_SPANNUNG_MAX_WERT.GetValueOrDefault();
                zfsResult.STAT_SYSKONTEXT_SPANNUNG_MIN_WERT = sourceItems.STAT_SYSKONTEXT_SPANNUNG_MIN_WERT.GetValueOrDefault();
                zfsResult.STAT_SYSKONTEXT_TEMPERATUR_AUSSEN_WERT = sourceItems.STAT_SYSKONTEXT_TEMPERATUR_AUSSEN_WERT.GetValueOrDefault();
                zfsResult.STAT_SYSKONTEXT_TEMPERATUR_MOTOR_ANTRIEB_WERT = sourceItems.STAT_SYSKONTEXT_TEMPERATUR_MOTOR_ANTRIEB_WERT.GetValueOrDefault();
                zfsResult.STAT_SYSKONTEXT_FEHLERSPEICHERSPERRE_AKTIV_WERT = (byte)sourceItems.STAT_SYSKONTEXT_FEHLERSPEICHERSPERRE_AKTIV_WERT.GetValueOrDefault();
                zfsResult.STAT_SYSKONTEXT_KLEMMEN_BEI_FEHLER_WERT = (byte)sourceItems.STAT_SYSKONTEXT_KLEMMEN_BEI_FEHLER_WERT.GetValueOrDefault();
                zfsResult.STAT_SYSKONTEXT_KLEMMEN_VOR_FEHLER_WERT = (byte)sourceItems.STAT_SYSKONTEXT_KLEMMEN_VOR_FEHLER_WERT.GetValueOrDefault();
                zfsResult.STAT_SYSKONTEXT_OPSTATUS_BEI_FEHLER_WERT = (byte)sourceItems.STAT_SYSKONTEXT_OPSTATUS_BEI_FEHLER_WERT.GetValueOrDefault();
                zfsResult.STAT_SYSKONTEXT_OPSTATUS_VOR_FEHLER_WERT = (byte)sourceItems.STAT_SYSKONTEXT_OPSTATUS_VOR_FEHLER_WERT.GetValueOrDefault();
                zfsResult.STAT_SYSKONTEXT_WEGSTRECKE_KILOMETER_WERT = sourceItems.STAT_SYSKONTEXT_WEGSTRECKE_KILOMETER_WERT.GetValueOrDefault();
                zfsResult.STAT_SYSKONTEXT_WEGSTRECKE_METER_WERT = sourceItems.STAT_SYSKONTEXT_WEGSTRECKE_METER_WERT.GetValueOrDefault();
                zfsResult.STAT_SYSKONTEXT_ZEITSTEMPEL_WERT = sourceItems.STAT_SYSKONTEXT_ZEITSTEMPEL_WERT.GetValueOrDefault();
                zfsResult.STAT_SYSKONTEXT_ZEIT_ERSTE_KL_15_EIN_WERT = sourceItems.STAT_SYSKONTEXT_ZEIT_ERSTE_KL_15_EIN_WERT.GetValueOrDefault();
                zfsResult.STAT_SYSKONTEXT_ZEIT_ERSTE_KL_50_EIN_WERT = sourceItems.STAT_SYSKONTEXT_ZEIT_ERSTE_KL_50_EIN_WERT.GetValueOrDefault();
                zfsResult.STAT_SYSKONTEXT_ZEIT_ERSTE_KL_R_EIN_WERT = sourceItems.STAT_SYSKONTEXT_ZEIT_ERSTE_KL_R_EIN_WERT.GetValueOrDefault();
                zfsResult.STAT_SYSKONTEXT_ZEIT_WECKEN_WERT = sourceItems.STAT_SYSKONTEXT_ZEIT_WECKEN_WERT.GetValueOrDefault();
                zfsResult.STAT_SYSKONTEXT_ZEIT_KLEMMENWECHSEL_WERT = sourceItems.STAT_SYSKONTEXT_ZEIT_KLEMMENWECHSEL_WERT.GetValueOrDefault();
                zfsResult.STAT_SYSKONTEXT_ZEIT_OPSTATUSWECHSEL_WERT = sourceItems.STAT_SYSKONTEXT_ZEIT_OPSTATUSWECHSEL_WERT.GetValueOrDefault();
                zfsResult.STAT_SYSKONTEXT_BASIS_TN_WERT = sourceItems.STAT_SYSKONTEXT_BASIS_TN_WERT;
                zfsResult.STAT_SYSKONTEXT_FUNKT_TN_WERT = sourceItems.STAT_SYSKONTEXT_FUNKT_TN_WERT;
                zfsResult.STAT_SYSKONTEXT_PWF_BEI_FEHLER_WERT = sourceItems.STAT_SYSKONTEXT_PWF_BEI_FEHLER_WERT;
                zfsResult.STAT_SYSKONTEXT_PWF_VOR_PWF_BEI_FEHLER_WERT = sourceItems.STAT_SYSKONTEXT_PWF_VOR_PWF_BEI_FEHLER_WERT;
                zfsResult.STAT_SYSKONTEXT_SCHLSLPRFL_AKT_WERT = sourceItems.STAT_SYSKONTEXT_SCHLSLPRFL_AKT_WERT;
                zfsResult.STAT_SYSKONTEXT_SPANNUNG2_MAX_WERT = sourceItems.STAT_SYSKONTEXT_SPANNUNG2_MAX_WERT;
                zfsResult.STAT_SYSKONTEXT_SPANNUNG2_MIN_WERT = sourceItems.STAT_SYSKONTEXT_SPANNUNG2_MIN_WERT;
                zfsResult.STAT_SYSKONTEXT_SPANNUNG_HV_SYSTEM_WERT = sourceItems.STAT_SYSKONTEXT_SPANNUNG_HV_SYSTEM_WERT;
                zfsResult.STAT_SYSKONTEXT_WEGSTRECKE_INSYNC_WERT = sourceItems.STAT_SYSKONTEXT_WEGSTRECKE_INSYNC_WERT;
                zfsResult.STAT_SYSKONTEXT_ZEIT_LETZTER_PWF_WECHSEL_WERT = sourceItems.STAT_SYSKONTEXT_ZEIT_LETZTER_PWF_WECHSEL_WERT;
                zfsResult.STAT_ZFS_KOMPLEX = sourceItems.STAT_ZFS_KOMPLEX;
                zfsResult.JOB_STATUS = sourceItems.JOB_STATUS;
                list.Add(zfsResult);
            }
            return list;
        }
    }
}
