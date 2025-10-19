using System;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;

// Token: 0x020021E5 RID: 8677
[Obfuscation(Feature = "dead code", Exclude = true, StripAfterObfuscation = false)]
public class Class3649
{
	// Token: 0x06010CB3 RID: 68787 RVA: 0x00641000 File Offset: 0x0063F200
	static Class3649()
	{
		for (;;)
		{
			int num = Class3655.smethod_1(78);
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_97;
				case 1:
					goto IL_8C;
				case 2:
					goto IL_78;
				case 3:
					goto IL_21;
				case 4:
					Class3649.Byte_1 = new byte[4];
					goto IL_0D;
				case 5:
					goto IL_0D;
				case 6:
					return;
				}
				break;
				IL_21:
				byte[] byte_ = Class3649.Byte_0;
				int num2 = 1;
				Class3649.Byte_1[1] = 83;
				byte_[num2] = 83;
				num = Class3655.smethod_1(83);
				continue;
				IL_0D:
				byte[] byte_2 = Class3649.Byte_0;
				int num3 = 0;
				Class3649.Byte_1[0] = 82;
				byte_2[num3] = 82;
				goto IL_21;
			}
		}
		IL_78:
		byte[] byte_3 = Class3649.Byte_0;
		int num4 = 2;
		Class3649.Byte_1[2] = 65;
		byte_3[num4] = 65;
		IL_8C:
		Class3649.Byte_0[3] = 49;
		IL_97:
		Class3649.Byte_1[3] = 50;
	}

	// Token: 0x06010CB4 RID: 68788 RVA: 0x006410B0 File Offset: 0x0063F2B0
	public static Stream smethod_0(Stream stream_0)
	{
		BinaryReader binaryReader = new BinaryReader(stream_0);
		DESCryptoServiceProvider descryptoServiceProvider = new DESCryptoServiceProvider();
		int num = (int)binaryReader.ReadUInt16();
		byte[] array = new byte[num];
		byte[] array2;
		for (;;)
		{
			int num2 = Class3655.smethod_1(80);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_7B;
				case 1:
					binaryReader.Read(array, 0, num);
					goto IL_1D;
				case 2:
					goto IL_95;
				case 3:
					goto IL_81;
				case 4:
					goto IL_1D;
				case 5:
					goto IL_6D;
				case 6:
					goto IL_8A;
				}
				break;
				IL_1D:
				array2 = new byte[4];
				num2 = Class3655.smethod_1(82);
			}
		}
		IL_6D:
		binaryReader.Read(array2, 0, 4);
		IL_7B:
		int num3 = 0;
		IL_81:
		if (num3 != 0)
		{
			goto IL_95;
		}
		goto IL_90;
		IL_8A:
		num3++;
		IL_90:
		if (num3 >= num)
		{
			BinaryReader binaryReader2 = new BinaryReader(new MemoryStream(array, false));
			bool flag;
			RSACryptoServiceProvider rsacryptoServiceProvider;
			int num5;
			byte[] array3;
			byte[] array4;
			bool flag2;
			bool flag3;
			for (;;)
			{
				int num4 = Class3655.smethod_1(76);
				for (;;)
				{
					switch (num4)
					{
					case 0:
						goto IL_12D;
					case 1:
						goto IL_139;
					case 2:
						goto IL_104;
					case 3:
						goto IL_F2;
					case 4:
						goto IL_DA;
					case 5:
						goto IL_CA;
					case 6:
						goto IL_121;
					case 7:
						goto IL_FE;
					case 8:
						goto IL_E6;
					case 9:
						binaryReader2.ReadString();
						goto IL_121;
					case 10:
						goto IL_BE;
					case 11:
						goto IL_190;
					}
					break;
					IL_104:
					if (flag)
					{
						num4 = Class3655.smethod_1(85);
						continue;
					}
					goto IL_18D;
					IL_FE:
					rsacryptoServiceProvider = null;
					goto IL_104;
					IL_F2:
					array3 = new byte[num5];
					goto IL_FE;
					IL_E6:
					num5 = (int)binaryReader2.ReadByte();
					goto IL_F2;
					IL_DA:
					flag = binaryReader2.ReadBoolean();
					goto IL_E6;
					IL_CA:
					int num6;
					binaryReader2.Read(array4, 0, num6);
					goto IL_DA;
					IL_BE:
					array4 = new byte[num6];
					goto IL_CA;
					IL_139:
					num6 = binaryReader2.ReadInt32();
					goto IL_BE;
					IL_12D:
					flag2 = binaryReader2.ReadBoolean();
					goto IL_139;
					IL_121:
					flag3 = binaryReader2.ReadBoolean();
					goto IL_12D;
				}
			}
			IL_18D:
			bool flag4 = false;
			goto IL_191;
			IL_190:
			flag4 = true;
			IL_191:
			if (!flag4)
			{
				byte[] publicKey = Assembly.GetExecutingAssembly().GetName().GetPublicKey();
				if (publicKey != null)
				{
					if (publicKey.Length == 160)
					{
						Buffer.BlockCopy(publicKey, 12, array3, 0, num5);
						for (;;)
						{
							switch (Class3655.smethod_1(80))
							{
							case 0:
								goto IL_1FF;
							case 1:
								goto IL_1EA;
							case 2:
								goto IL_209;
							}
						}
						IL_1EA:
						byte[] array5 = array3;
						int num7 = 5;
						array5[num7] |= 128;
						IL_1FF:
						rsacryptoServiceProvider = new RSACryptoServiceProvider();
						IL_209:
						rsacryptoServiceProvider.ImportParameters(Class3649.smethod_3(publicKey));
						goto IL_21F;
					}
				}
				throw new InvalidOperationException();
			}
			IL_21F:
			if (flag3)
			{
				if (flag)
				{
					binaryReader2.Read(array3, 0, num5);
				}
				int num8 = (int)binaryReader2.ReadByte();
				byte[] array6 = new byte[num8];
				binaryReader2.Read(array6, 0, num8);
				descryptoServiceProvider.IV = array6;
				descryptoServiceProvider.Key = array3;
			}
			MemoryStream memoryStream = new MemoryStream();
			if (flag3)
			{
				using (CryptoStream cryptoStream = new CryptoStream(binaryReader.BaseStream, descryptoServiceProvider.CreateDecryptor(), CryptoStreamMode.Read))
				{
					if (flag2)
					{
						Class3655.smethod_0(cryptoStream, memoryStream);
						goto IL_2EC;
					}
					Class3649.smethod_2(cryptoStream, memoryStream);
					goto IL_2EC;
				}
			}
			if (flag2)
			{
				Class3655.smethod_0(binaryReader.BaseStream, memoryStream);
			}
			else
			{
				Class3649.smethod_2(binaryReader.BaseStream, memoryStream);
			}
			IL_2EC:
			if (rsacryptoServiceProvider != null)
			{
				memoryStream.Position = 0L;
				if (!Class3649.smethod_5(rsacryptoServiceProvider, memoryStream, array4))
				{
					throw new InvalidOperationException();
				}
			}
			memoryStream.Position = 0L;
			return memoryStream;
		}
		IL_95:
		array[num3] ^= array2[num3 % 4];
		goto IL_8A;
	}

	// Token: 0x06010CB5 RID: 68789 RVA: 0x00641400 File Offset: 0x0063F600
	public static byte[] smethod_1(byte[] byte_2, int int_0, int int_1)
	{
		if (byte_2 != null && byte_2.Length >= int_0 + int_1)
		{
			byte[] array = new byte[int_1];
			Array.Copy(byte_2, int_0, array, 0, int_1);
			return array;
		}
		return null;
	}

	// Token: 0x06010CB6 RID: 68790 RVA: 0x00641434 File Offset: 0x0063F634
	public static void smethod_2(Stream stream_0, Stream stream_1)
	{
		byte[] array = new byte[4096];
		for (;;)
		{
			int num = stream_0.Read(array, 0, array.Length);
			if (num <= 0)
			{
				break;
			}
			stream_1.Write(array, 0, num);
		}
	}

	// Token: 0x06010CB7 RID: 68791 RVA: 0x00641468 File Offset: 0x0063F668
	public static RSAParameters smethod_3(byte[] byte_2)
	{
		bool flag;
		if ((flag = (byte_2.Length == 160)) && !Class3649.smethod_4(byte_2, Class3649.Byte_0, 20))
		{
			return default(RSAParameters);
		}
		if (!flag && !Class3649.smethod_4(byte_2, Class3649.Byte_1, 8))
		{
			return default(RSAParameters);
		}
		RSAParameters rsaparameters = default(RSAParameters);
		int num = flag ? 20 : 8;
		int num3;
		for (;;)
		{
			int num2 = Class3655.smethod_1(82);
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_117;
				case 1:
					goto IL_109;
				case 2:
					goto IL_F7;
				case 3:
					goto IL_95;
				case 4:
					goto IL_87;
				case 5:
					num += 8;
					goto IL_AD;
				case 6:
					goto IL_9C;
				case 7:
					goto IL_AD;
				case 8:
					goto IL_75;
				case 9:
					goto IL_123;
				}
				break;
				IL_9C:
				num3 = 128;
				num2 = Class3655.smethod_1(83);
				continue;
				IL_95:
				num += num3;
				goto IL_9C;
				IL_87:
				Array.Reverse(rsaparameters.Exponent);
				goto IL_95;
				IL_75:
				rsaparameters.Exponent = Class3649.smethod_1(byte_2, num, num3);
				goto IL_87;
				IL_AD:
				num3 = 4;
				goto IL_75;
			}
		}
		IL_F7:
		rsaparameters.Modulus = Class3649.smethod_1(byte_2, num, num3);
		IL_109:
		Array.Reverse(rsaparameters.Modulus);
		IL_117:
		bool flag2;
		if (!flag)
		{
			flag2 = true;
			goto IL_124;
		}
		IL_123:
		flag2 = false;
		IL_124:
		if (!flag2)
		{
			return rsaparameters;
		}
		num += num3;
		for (;;)
		{
			int num4 = Class3655.smethod_1(88);
			for (;;)
			{
				switch (num4)
				{
				case 0:
					goto IL_294;
				case 1:
					goto IL_1FF;
				case 2:
					goto IL_27F;
				case 3:
					goto IL_160;
				case 4:
					goto IL_21F;
				case 5:
					goto IL_159;
				case 6:
					goto IL_28D;
				case 7:
					goto IL_206;
				case 8:
					goto IL_26D;
				case 9:
					goto IL_236;
				case 10:
					goto IL_267;
				case 11:
					goto IL_250;
				case 12:
					goto IL_22E;
				case 13:
					goto IL_14B;
				case 14:
					goto IL_20D;
				case 15:
					goto IL_138;
				case 16:
					goto IL_23D;
				case 17:
					goto IL_1F1;
				case 18:
					goto IL_29E;
				case 19:
					goto IL_167;
				case 20:
					goto IL_2B1;
				case 21:
					goto IL_25F;
				case 22:
					num3 = 64;
					goto IL_138;
				case 23:
					return rsaparameters;
				}
				break;
				IL_167:
				rsaparameters.Q = Class3649.smethod_1(byte_2, num, num3);
				num4 = Class3655.smethod_1(91);
				continue;
				IL_160:
				num3 = 64;
				goto IL_167;
				IL_159:
				num += num3;
				goto IL_160;
				IL_14B:
				Array.Reverse(rsaparameters.P);
				goto IL_159;
				IL_138:
				rsaparameters.P = Class3649.smethod_1(byte_2, num, num3);
				goto IL_14B;
			}
		}
		IL_1F1:
		Array.Reverse(rsaparameters.Q);
		IL_1FF:
		num += num3;
		IL_206:
		num3 = 64;
		IL_20D:
		rsaparameters.DP = Class3649.smethod_1(byte_2, num, num3);
		IL_21F:
		Array.Reverse(rsaparameters.DP);
		IL_22E:
		num += num3;
		IL_236:
		num3 = 64;
		IL_23D:
		rsaparameters.DQ = Class3649.smethod_1(byte_2, num, num3);
		IL_250:
		Array.Reverse(rsaparameters.DQ);
		IL_25F:
		num += num3;
		IL_267:
		num3 = 64;
		IL_26D:
		rsaparameters.InverseQ = Class3649.smethod_1(byte_2, num, num3);
		IL_27F:
		Array.Reverse(rsaparameters.InverseQ);
		IL_28D:
		num += num3;
		IL_294:
		num3 = 128;
		IL_29E:
		rsaparameters.D = Class3649.smethod_1(byte_2, num, num3);
		IL_2B1:
		Array.Reverse(rsaparameters.D);
		return rsaparameters;
	}

	// Token: 0x06010CB8 RID: 68792 RVA: 0x00641738 File Offset: 0x0063F938
	public static bool smethod_4(byte[] byte_2, byte[] byte_3, int int_0)
	{
		int num = 0;
		for (;;)
		{
			switch (Class3655.smethod_1(84))
			{
			case 0:
				goto IL_21;
			case 1:
				goto IL_32;
			case 2:
				return false;
			}
		}
		IL_21:
		if (num != 0)
		{
			goto IL_32;
		}
		IL_2C:
		if (num >= byte_3.Length)
		{
			return true;
		}
		IL_32:
		if (byte_2[num + int_0] == byte_3[num])
		{
			num++;
			goto IL_2C;
		}
		return false;
	}

	// Token: 0x06010CB9 RID: 68793 RVA: 0x00641788 File Offset: 0x0063F988
	public static bool smethod_5(RSACryptoServiceProvider rsacryptoServiceProvider_0, Stream stream_0, byte[] byte_2)
	{
		byte[] rgbHash = new SHA1CryptoServiceProvider().ComputeHash(stream_0);
		return rsacryptoServiceProvider_0.VerifyHash(rgbHash, null, byte_2);
	}

	// Token: 0x0400CF00 RID: 52992
	[NonSerialized]
	public static byte[] Byte_0 = new byte[4];

	// Token: 0x0400CF01 RID: 52993
	[NonSerialized]
	public static byte[] Byte_1;
}
