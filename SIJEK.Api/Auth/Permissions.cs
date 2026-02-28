public static class Permissions
{
    public const string DekreEvaluation = "DEKRE.EVALUATION";
    public const string DekreGarantie = "DEKRE.GARANTIE";
    public const string DekreAvalise = "DEKRE.AVALISE";
    public const string DekreProofResidence = "DEKRE.PROOF_RESIDENCE";
    public const string DekreProjetFinancement = "DEKRE.PROJET_FINANCEMENT";

    public const string OpefBazDone2 = "OPEF.BAZDONE2";
    public const string OpefRapokliyanDekese = "OPEF.RAPO_KLIYAN_DEKESE";
    public const string OpefRaporezimePeriyod = "OPEF.RAPO_REZIME_PERIYOD";
    public const string OpefEtaRezilta = "OPEF.ETA_REZILTA";
    public const string OpefRapoPaSosyal = "OPEF.RAPO_PA_SOSYAL";
    public const string OpefBnr = "OPEF.BNR";
    public const string OpefBilan = "OPEF.BILAN";
    public const string OpefRaporepartisyonBenefis = "OPEF.RAPO_REPARTISYON_BENEFIS";

    public const string PfKrediKalandriye = "PF_KREDI.KALANDRIYE";
    public const string PfKrediKontraDekesman = "PF_KREDI.KONTRA_DEKESEMAN";
    public const string PfKrediSimilasyonAmortisman = "PF_KREDI.SIMILASYON_AMORTISMAN";

    public const string KourantRapoKontKouran = "KOURANT.RAPO_KONT_KOURAN";
    public const string KourantRapoTikes = "KOURANT.RAPO_TIKES";
    public const string KourantRapoRekiperasyon = "KOURANT.RAPO_REKIPERASYON_JOUNALYE";
    public const string KourantFomRanflou = "KOURANT.FOM_RANFLOU";

    public const string SwiviAktif = "SWIVI.AKTIF";
    public const string SwiviAnReta = "SWIVI.AN_RETA";
    public const string SwiviDekese = "SWIVI.DEKESE";
    public const string SwiviPeye = "SWIVI.PEYE";
    public const string SwiviApwouve = "SWIVI.APWOUVE";
    public const string SwiviVizit = "SWIVI.VIZIT";

    public const string InvestiseImaj = "INVESTISE.IMAJ";
    public const string InvestiseKontra = "INVESTISE.KONTRA";
    public const string InvestiseSetifika = "INVESTISE.SETIFIKA";
    public const string InvestiseBenefisye = "INVESTISE.BENEFISYE";

    public const string AnplwaCv = "ANPLWA.CV";
    public const string AnplwaPrevDomisil = "ANPLWA.PREV_DOMISIL";
    public const string AnplwaKontraTravay = "ANPLWA.KONTRA_TRAVAY";
    public const string AnplwaVerifReferans = "ANPLWA.VERIF_REFERANS";

    public static readonly IReadOnlyList<string> All = new List<string>
    {
        DekreEvaluation,
        DekreGarantie,
        DekreAvalise,
        DekreProofResidence,
        DekreProjetFinancement,
        OpefBazDone2,
        OpefRapokliyanDekese,
        OpefRaporezimePeriyod,
        OpefEtaRezilta,
        OpefRapoPaSosyal,
        OpefBnr,
        OpefBilan,
        OpefRaporepartisyonBenefis,
        PfKrediKalandriye,
        PfKrediKontraDekesman,
        PfKrediSimilasyonAmortisman,
        KourantRapoKontKouran,
        KourantRapoTikes,
        KourantRapoRekiperasyon,
        KourantFomRanflou,
        SwiviAktif,
        SwiviAnReta,
        SwiviDekese,
        SwiviPeye,
        SwiviApwouve,
        SwiviVizit,
        InvestiseImaj,
        InvestiseKontra,
        InvestiseSetifika,
        InvestiseBenefisye,
        AnplwaCv,
        AnplwaPrevDomisil,
        AnplwaKontraTravay,
        AnplwaVerifReferans
    };
}
