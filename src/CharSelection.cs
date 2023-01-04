using System.Collections.Generic;

namespace MMXOnline;

public class CharSelection
{
	public string name;

	public int mappedCharNum;

	public int mappedCharArmor;

	public int mappedCharMaverick;

	public string sprite;

	public int frameIndex;

	public static int sigmaIndex => (Options.main?.sigmaLoadout?.sigmaForm).GetValueOrDefault();

	public static List<CharSelection> selections => new List<CharSelection>
	{
		new CharSelection("X", 0, 1, 0, "menu_megaman", 0),
		new CharSelection("Zero", 1, 1, 0, "menu_zero", 0),
		new CharSelection("Vile", 2, 1, 0, "menu_vile", 0),
		new CharSelection("Axl", 3, 1, 0, "menu_axl", 0),
		new CharSelection("Sigma", 4, 1, 0, "menu_sigma", sigmaIndex),
		//new CharSelection("M. Hunters", 105, 1, 0, "velg_idle", 0)
	};

	public static List<CharSelection> selections1v1 => new List<CharSelection>
	{
		new CharSelection("X(X1)", 0, 1, 0, "menu_megaman", 1),
		new CharSelection("X(X2)", 0, 2, 0, "menu_megaman", 2),
		new CharSelection("X(X3)", 0, 3, 0, "menu_megaman", 3),
		new CharSelection("Zero", 1, 1, 0, "menu_zero", 0),
		new CharSelection("Vile", 2, 1, 0, "menu_vile", 0),
		new CharSelection("Axl", 3, 1, 0, "menu_axl", 0),
		new CharSelection("Sigma", 4, 1, 0, "menu_sigma", sigmaIndex),
		new CharSelection("C.Penguin", 5, 1, 0, "chillp_idle", 0),
		new CharSelection("S.Mandrill", 6, 1, 1, "sparkm_idle", 0),
		new CharSelection("A.Armadillo", 7, 1, 2, "armoreda_idle", 0),
		new CharSelection("L.Octopus", 8, 1, 3, "launcho_idle", 0),
		new CharSelection("B.Kuwanger", 9, 1, 4, "boomerk_idle", 0),
		new CharSelection("S.Chameleon", 10, 1, 5, "stingc_idle", 0),
		new CharSelection("S.Eagle", 11, 1, 6, "storme_idle", 0),
		new CharSelection("F.Mammoth", 12, 1, 7, "flamem_idle", 0),
		new CharSelection("Velguarder", 13, 1, 8, "velg_idle", 0),
		new CharSelection("W.Sponge", 14, 1, 9, "wsponge_idle", 0),
		new CharSelection("W.Gator", 15, 1, 10, "wheelg_idle", 0),
		new CharSelection("B.Crab", 16, 1, 11, "bcrab_idle", 0),
		new CharSelection("F.Stag", 17, 1, 12, "fstag_idle", 0),
		new CharSelection("M.Moth", 18, 1, 13, "morphm_idle", 0),
		new CharSelection("M.Centipede", 19, 1, 14, "magnac_idle", 0),
		new CharSelection("C.Snail", 20, 1, 15, "csnail_idle", 0),
		new CharSelection("O.Ostrich", 21, 1, 16, "overdriveo_idle", 0),
		new CharSelection("Fake Zero", 22, 1, 17, "fakezero_idle", 0),
		new CharSelection("B.Buffalo", 23, 1, 18, "bbuffalo_idle", 0),
		new CharSelection("T.Seahorse", 24, 1, 19, "tseahorse_idle", 0),
		new CharSelection("T.Rhino", 25, 1, 20, "tunnelr_idle", 0),
		new CharSelection("V.Catfish", 26, 1, 21, "voltc_idle", 0),
		new CharSelection("C.Crawfish", 27, 1, 22, "crushc_idle", 0),
		new CharSelection("N.Tiger", 28, 1, 23, "neont_idle", 0),
		new CharSelection("G.Beetle", 29, 1, 24, "gbeetle_idle", 0),
		new CharSelection("B.Hornet", 30, 1, 25, "bhornet_idle", 0),
		new CharSelection("Dr.Doppler", 31, 1, 26, "drdoppler_idle", 0)
	};

	public CharSelection(string name, int mappedCharNum, int mappedCharArmor, int mappedCharMaverick, string sprite, int frameIndex)
	{
		this.name = name;
		this.mappedCharNum = mappedCharNum;
		this.mappedCharArmor = mappedCharArmor;
		this.mappedCharMaverick = mappedCharMaverick;
		this.sprite = sprite;
		this.frameIndex = frameIndex;
	}
}
