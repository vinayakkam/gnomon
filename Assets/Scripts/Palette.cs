using UnityEngine;

/// Every colour in the game comes from here.
public static class Palette
{
    static Color H(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);

    public static readonly Color Grass = H(0x6FA65A), GrassLight = H(0x8DBD63), GrassDark = H(0x4C8455);
    public static readonly Color Soil = H(0x8A5E48), SoilDark = H(0x68443F);
    public static readonly Color Path = H(0xD3B07A), PathDark = H(0xB58F62);
    public static readonly Color Stone = H(0xA9A296), StoneDark = H(0x7C7681), StoneLight = H(0xCBC3AE);
    public static readonly Color Plaster = H(0xEADBBB), Wood = H(0x7B4F3A), WoodDark = H(0x543640);
    public static readonly Color Roof = H(0xBF5B4B), RoofDark = H(0x93404A);
    public static readonly Color Leaf = H(0x3F8A62), LeafLight = H(0x66AE68), LeafDark = H(0x2C6458);
    public static readonly Color Water = H(0x3E8FA8), WaterLight = H(0x7CC7C9);
    public static readonly Color Cloak = H(0x23737F), CloakLight = H(0x3BA39B), CloakDark = H(0x1B4A60);
    public static readonly Color Skin = H(0xF0C49A), Hollow = H(0xE9E4F2), HollowDark = H(0xAFA6CC);
    public static readonly Color Ink = H(0x231B34), Shade = H(0x3A2560), ShadeLight = H(0x8E5BD0);
    public static readonly Color Gold = H(0xFFC94A), GoldLight = H(0xFFF0B0), Ember = H(0xF07B3F), Rose = H(0xE0506A);
    // Natural colours for the 3D models.
    public static readonly Color Coat = H(0x3E6468), Leather = H(0x6A4A34), LeatherDark = H(0x3E2C24), Linen = H(0xB9A88A), Hair = H(0x4A3224), Grey = H(0xC9C6BE);
    public static readonly Color Face = H(0xCF9C7C), Rust = H(0x8C4A38), Moss = H(0x6E7F4A), Bone = H(0xC4BDB0), Void = H(0x08060C), Pale = H(0xA9A7AE), Brass = H(0xD6A24A), Glass = H(0xFFD98A);
    public static readonly Color Clear = new Color(0, 0, 0, 0);

    public static Color A(this Color c, float a) { c.a = a; return c; }
}
