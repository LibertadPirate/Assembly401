using System;
using System.IO;
using UnityEngine;

// Token: 0x020021DB RID: 8667
public abstract class GClass4077
{
	// Token: 0x06010C90 RID: 68752 RVA: 0x0063FF00 File Offset: 0x0063E100
	public static byte[] EncodeToTGA(this Texture2D tex, GClass4077.Compression compression = GClass4077.Compression.RLE)
	{
		int num = (tex.format == TextureFormat.ARGB32 || tex.format == TextureFormat.RGBA32) ? 4 : 3;
		byte[] result;
		using (MemoryStream memoryStream = new MemoryStream(18 + tex.width * tex.height * num))
		{
			using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
			{
				binaryWriter.Write(0);
				binaryWriter.Write(0);
				binaryWriter.Write((compression == GClass4077.Compression.None) ? 2 : 10);
				binaryWriter.Write(0);
				binaryWriter.Write(0);
				binaryWriter.Write(0);
				binaryWriter.Write(0);
				binaryWriter.Write(0);
				binaryWriter.Write((short)tex.width);
				binaryWriter.Write((short)tex.height);
				binaryWriter.Write((byte)(num * 8));
				binaryWriter.Write(8);
				Color32[] pixels = tex.GetPixels32();
				if (compression == GClass4077.Compression.None)
				{
					foreach (Color32 color in pixels)
					{
						binaryWriter.Write(color.r);
						binaryWriter.Write(color.g);
						binaryWriter.Write(color.b);
						if (num == 4)
						{
							binaryWriter.Write(color.a);
						}
					}
				}
				else
				{
					int k;
					for (int j = 0; j < pixels.Length; j = k)
					{
						Color32 color2 = pixels[j];
						bool flag = j != pixels.Length - 1 && GClass4077.smethod_0(pixels[j], pixels[j + 1]);
						int num2 = (j / tex.width + 1) * tex.width;
						int num3 = Mathf.Min(new int[]
						{
							j + 128,
							pixels.Length,
							num2
						});
						for (k = j + 1; k < num3; k++)
						{
							bool flag2 = GClass4077.smethod_0(pixels[k - 1], pixels[k]);
							if ((!flag && flag2) || (flag && !flag2))
							{
								break;
							}
						}
						int num4 = k - j;
						if (flag)
						{
							binaryWriter.Write((byte)(num4 - 1 | 128));
							binaryWriter.Write(color2.r);
							binaryWriter.Write(color2.g);
							binaryWriter.Write(color2.b);
							if (num == 4)
							{
								binaryWriter.Write(color2.a);
							}
						}
						else
						{
							binaryWriter.Write((byte)(num4 - 1));
							for (int l = j; l < k; l++)
							{
								Color32 color3 = pixels[l];
								binaryWriter.Write(color3.r);
								binaryWriter.Write(color3.g);
								binaryWriter.Write(color3.b);
								if (num == 4)
								{
									binaryWriter.Write(color3.a);
								}
							}
						}
					}
				}
				binaryWriter.Write(0);
				binaryWriter.Write(0);
				binaryWriter.Write(GClass4077.Byte_0);
			}
			result = memoryStream.ToArray();
		}
		return result;
	}

	// Token: 0x06010C91 RID: 68753 RVA: 0x0022E7DD File Offset: 0x0022C9DD
	public static bool smethod_0(Color32 first, Color32 second)
	{
		return first.r == second.r && first.g == second.g && first.b == second.b && first.a == second.a;
	}

	// Token: 0x0400CE81 RID: 52865
	[NonSerialized]
	public static byte[] Byte_0 = new byte[]
	{
		84,
		82,
		85,
		69,
		86,
		73,
		83,
		73,
		79,
		78,
		45,
		88,
		70,
		73,
		76,
		69,
		46,
		0
	};

	// Token: 0x02003909 RID: 14601
	public enum Compression
	{
		// Token: 0x04012661 RID: 75361
		None,
		// Token: 0x04012662 RID: 75362
		RLE
	}
}
