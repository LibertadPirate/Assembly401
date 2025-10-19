using System;
using System.IO;

// Token: 0x020021EB RID: 8683
public class Class3655
{
	// Token: 0x06010CD2 RID: 68818 RVA: 0x0064271C File Offset: 0x0064091C
	public static void smethod_0(Stream stream_0, Stream stream_1)
	{
		byte[] array = new byte[4096];
		Class3655.Class3656 @class = new Class3655.Class3656(stream_0);
		for (;;)
		{
			IL_42:
			int num = @class.method_0(array, 0, array.Length);
			for (;;)
			{
				switch (Class3655.smethod_1(84))
				{
				case 0:
					goto IL_31;
				case 1:
					goto IL_37;
				case 2:
					goto IL_42;
				}
			}
			IL_37:
			stream_1.Write(array, 0, num);
			continue;
			IL_31:
			if (num > 0)
			{
				goto IL_37;
			}
			break;
		}
	}

	// Token: 0x06010CD4 RID: 68820 RVA: 0x0064277C File Offset: 0x0064097C
	public static int smethod_1(int int_0)
	{
		switch (int_0)
		{
		case 76:
			return 9;
		case 77:
			return 3;
		case 78:
			return 4;
		case 80:
			return 1;
		case 81:
			return 15;
		case 82:
			return 5;
		case 83:
			return 2;
		case 84:
			return 0;
		case 85:
			return 11;
		case 86:
			return 6;
		case 88:
			return 22;
		case 91:
			return 17;
		}
		return -1;
	}

	// Token: 0x0200392B RID: 14635
	public class Class3656
	{
		// Token: 0x060159E5 RID: 88549 RVA: 0x002636CA File Offset: 0x002618CA
		public Class3656(Stream stream_0)
		{
			this.Class3657_0 = new Class3655.Class3657(stream_0);
		}

		// Token: 0x060159E6 RID: 88550 RVA: 0x00720378 File Offset: 0x0071E578
		public int method_0(byte[] byte_0, int int_4, int int_5)
		{
			if (int_5 != 0 && !this.Bool_1)
			{
				int i = 0;
				IL_93:
				while (i < int_5)
				{
					while (this.Int_0 < 0 && !this.Bool_1)
					{
						this.Bool_1 = !this.method_1();
					}
					if (this.Bool_1)
					{
						break;
					}
					int num = this.method_2(byte_0, int_4 + i, int_5 - i);
					for (;;)
					{
						switch (Class3655.smethod_1(84))
						{
						case 0:
							goto IL_7C;
						case 1:
							goto IL_8D;
						case 2:
							goto IL_93;
						}
					}
					IL_7C:
					if (num <= 0)
					{
						this.Int_0 = -1;
						continue;
					}
					IL_8D:
					i += num;
				}
				return i;
			}
			return 0;
		}

		// Token: 0x060159E7 RID: 88551 RVA: 0x00720420 File Offset: 0x0071E620
		public bool method_1()
		{
			if (this.Bool_0)
			{
				return false;
			}
			this.Long_0 = this.Class3657_0.Long_0;
			for (;;)
			{
				int num = Class3655.smethod_1(78);
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_AD;
					case 1:
						goto IL_203;
					case 2:
						goto IL_1E4;
					case 3:
						goto IL_224;
					case 4:
						this.Bool_0 = (this.Class3657_0.method_0(1) > 0);
						goto IL_2C;
					case 5:
						goto IL_2C;
					case 6:
						goto IL_215;
					case 7:
						goto IL_1D1;
					case 8:
						goto IL_233;
					}
					break;
					IL_2C:
					this.Int_0 = this.Class3657_0.method_0(4);
					num = Class3655.smethod_1(84);
				}
			}
			IL_AD:
			if (this.Int_0 != 14)
			{
				if (this.Int_0 == 2)
				{
					Struct1343[] struct1343_ = Class3650.Struct1343_0;
					for (;;)
					{
						int num2 = Class3655.smethod_1(83);
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_13B;
							case 1:
								goto IL_128;
							case 2:
							{
								Struct1343[] struct1343_2 = Class3650.Struct1343_1;
								num2 = Class3655.smethod_1(77);
								continue;
							}
							case 3:
								goto IL_119;
							case 4:
								goto IL_233;
							}
							break;
						}
					}
					IL_119:
					this.Int_2 = 0;
					IL_128:
					this.Class3654_0 = Class3650.Class3654_0;
					IL_13B:
					this.Bool_2 = false;
					goto IL_233;
				}
				if (this.Int_0 == 10)
				{
					Struct1343[] struct1343_;
					Struct1343[] struct1343_2;
					this.method_6(this.Class3657_0, out struct1343_, out struct1343_2);
					for (;;)
					{
						switch (Class3655.smethod_1(84))
						{
						case 0:
							goto IL_19B;
						case 1:
							goto IL_1AA;
						case 2:
							goto IL_1C5;
						}
					}
					IL_19B:
					this.Int_2 = 0;
					IL_1AA:
					this.Class3654_0 = Class3650.smethod_4(struct1343_, struct1343_2);
					IL_1C5:
					this.Bool_2 = false;
					goto IL_233;
				}
				goto IL_233;
			}
			IL_1D1:
			this.Class3657_0.method_1();
			IL_1E4:
			int int_ = this.Class3657_0.method_0(16) ^ 28397;
			IL_203:
			this.Int_2 = int_;
			IL_215:
			this.Class3654_0 = null;
			IL_224:
			this.Bool_2 = true;
			IL_233:
			this.Long_1 = this.Class3657_0.Long_0;
			return true;
		}

		// Token: 0x060159E8 RID: 88552 RVA: 0x00720678 File Offset: 0x0071E878
		public int method_2(byte[] byte_0, int int_4, int int_5)
		{
			int num = int_4;
			if (this.Int_0 == 14)
			{
				if (this.Int_2 > 0)
				{
					int num2 = Math.Min(int_5, this.Int_2);
					for (;;)
					{
						int num3 = Class3655.smethod_1(84);
						for (;;)
						{
							switch (num3)
							{
							case 0:
								this.Class3657_0.method_2(byte_0, int_4, num2);
								goto IL_8C;
							case 1:
								goto IL_8C;
							case 2:
								goto IL_54;
							case 3:
								goto IL_6E;
							case 4:
								goto IL_42;
							case 5:
								goto IL_2BB;
							}
							break;
							IL_54:
							int_4 += num2;
							num3 = Class3655.smethod_1(82);
							continue;
							IL_42:
							int_5 -= num2;
							goto IL_54;
							IL_6E:
							this.Int_2 -= num2;
							goto IL_42;
							IL_8C:
							this.Class3658_0.method_1(byte_0, int_4, num2);
							goto IL_6E;
						}
					}
				}
			}
			else if (!this.Bool_2)
			{
				if (this.Int_3 > 0)
				{
					this.method_3(byte_0, ref int_4, ref int_5);
				}
				if (int_5 > 0)
				{
					do
					{
						int num4 = Class3655.Class3656.smethod_0(this.Class3657_0, this.Class3654_0.Class3653_0);
						this.Bool_2 = (num4 == 256);
						if (this.Bool_2)
						{
							break;
						}
						if (num4 < 256)
						{
							byte_0[int_4++] = (byte)num4;
							for (;;)
							{
								switch (Class3655.smethod_1(80))
								{
								case 0:
									goto IL_1A0;
								case 1:
									goto IL_188;
								case 2:
									goto IL_268;
								}
							}
							IL_1A0:
							int_5--;
							goto IL_268;
							IL_188:
							this.Class3658_0.method_0((byte)num4);
							goto IL_1A0;
						}
						if (num4 <= 285)
						{
							int int_6 = Class3655.Class3656.smethod_1(this.Class3657_0, num4);
							for (;;)
							{
								int num5 = Class3655.smethod_1(80);
								for (;;)
								{
									int int_7;
									switch (num5)
									{
									case 0:
										goto IL_241;
									case 1:
										int_7 = Class3655.Class3656.smethod_2(this.Class3657_0, this.Class3654_0.Class3653_1);
										goto IL_1DA;
									case 2:
										goto IL_1DA;
									case 3:
										goto IL_253;
									}
									break;
									IL_1DA:
									this.Int_1 = int_7;
									num5 = Class3655.smethod_1(84);
								}
							}
							IL_253:
							this.method_3(byte_0, ref int_4, ref int_5);
							goto IL_268;
							IL_241:
							this.Int_3 = int_6;
							goto IL_253;
						}
						IL_268:;
					}
					while (int_5 > 0);
				}
			}
			IL_2BB:
			this.Long_1 = this.Class3657_0.Long_0;
			return int_4 - num;
		}

		// Token: 0x060159E9 RID: 88553 RVA: 0x00720960 File Offset: 0x0071EB60
		public void method_3(byte[] byte_0, ref int int_4, ref int int_5)
		{
			int i = Math.Min(this.Int_3, int_5);
			byte[] array = this.Class3658_0.method_2(this.Int_1, Math.Min(i, this.Int_1));
			for (;;)
			{
				switch (Class3655.smethod_1(84))
				{
				case 0:
					goto IL_4B;
				case 1:
					goto IL_53;
				case 2:
					goto IL_B0;
				}
			}
			IL_B0:
			while (i > array.Length)
			{
				Array.Copy(array, 0, byte_0, int_4, array.Length);
				for (;;)
				{
					switch (Class3655.smethod_1(84))
					{
					case 0:
						goto IL_8E;
					case 1:
						goto IL_98;
					case 2:
						goto IL_A0;
					}
				}
				IL_A0:
				this.Class3658_0.method_1(array, 0, array.Length);
				continue;
				IL_98:
				i -= array.Length;
				goto IL_A0;
				IL_8E:
				int_4 += array.Length;
				goto IL_98;
			}
			Array.Copy(array, 0, byte_0, int_4, i);
			int_4 += i;
			this.Class3658_0.method_1(array, 0, i);
			return;
			IL_4B:
			int_5 -= i;
			IL_53:
			this.Int_3 -= i;
			goto IL_B0;
		}

		// Token: 0x060159EA RID: 88554 RVA: 0x00720A44 File Offset: 0x0071EC44
		public bool method_4(int int_4)
		{
			byte[] byte_ = new byte[1024];
			int num;
			while (int_4 > 0 && (num = this.method_0(byte_, 0, Math.Min(1024, int_4))) > 0)
			{
				int_4 -= num;
			}
			return int_4 <= 0;
		}

		// Token: 0x060159EB RID: 88555 RVA: 0x00720A88 File Offset: 0x0071EC88
		public void method_5()
		{
			byte[] byte_ = new byte[1024];
			while (this.method_0(byte_, 0, 1024) > 0)
			{
			}
		}

		// Token: 0x060159EC RID: 88556 RVA: 0x00720AB0 File Offset: 0x0071ECB0
		public static int smethod_0(Class3655.Class3657 class3657_1, Class3653 class3653_0)
		{
			while (class3653_0 != null && !class3653_0.Bool_0)
			{
				class3653_0 = ((class3657_1.method_0(1) > 0) ? class3653_0.Class3653_1 : class3653_0.Class3653_0);
			}
			return (int)class3653_0.Ushort_0;
		}

		// Token: 0x060159ED RID: 88557 RVA: 0x00720B00 File Offset: 0x0071ED00
		public static int smethod_1(Class3655.Class3657 class3657_1, int int_4)
		{
			int num;
			int num2;
			Class3650.smethod_7(int_4, out num, out num2);
			if (num2 > 0)
			{
				return num + class3657_1.method_0(num2);
			}
			return num;
		}

		// Token: 0x060159EE RID: 88558 RVA: 0x00720B28 File Offset: 0x0071ED28
		public static int smethod_2(Class3655.Class3657 class3657_1, Class3653 class3653_0)
		{
			int num = Class3655.Class3656.smethod_0(class3657_1, class3653_0);
			int num3;
			int num4;
			for (;;)
			{
				int num2 = Class3655.smethod_1(84);
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num3 = Class3650.Int_3[num];
						goto IL_19;
					case 1:
						goto IL_19;
					case 2:
						goto IL_59;
					case 3:
						goto IL_0A;
					case 4:
						goto IL_68;
					}
					break;
					IL_0A:
					if (num4 > 0)
					{
						num2 = Class3655.smethod_1(83);
						continue;
					}
					return num3;
					IL_19:
					num4 = Class3650.Int_4[num];
					goto IL_0A;
				}
			}
			IL_59:
			int num5 = class3657_1.method_0(num4);
			IL_68:
			return num3 + num5;
		}

		// Token: 0x060159EF RID: 88559 RVA: 0x00720BA0 File Offset: 0x0071EDA0
		public void method_6(Class3655.Class3657 class3657_1, out Struct1343[] struct1343_0, out Struct1343[] struct1343_1)
		{
			int num = class3657_1.method_0(5) + 257;
			for (;;)
			{
				switch (Class3655.smethod_1(83))
				{
				case 0:
					goto IL_66;
				case 1:
					goto IL_72;
				case 2:
					goto IL_43;
				case 3:
					goto IL_78;
				case 4:
					goto IL_5D;
				case 5:
					goto IL_8C;
				case 6:
					goto IL_50;
				case 7:
					goto IL_81;
				}
			}
			IL_43:
			int num2 = class3657_1.method_0(5) + 1;
			IL_50:
			int num3 = class3657_1.method_0(4) + 4;
			IL_5D:
			int[] int_ = Class3650.Int_0;
			IL_66:
			int[] array = new int[19];
			IL_72:
			int num4 = 0;
			IL_78:
			if (num4 != 0)
			{
				goto IL_8C;
			}
			goto IL_87;
			IL_81:
			num4++;
			IL_87:
			if (num4 >= num3)
			{
				Class3653 class3653_ = Class3650.smethod_5(Class3650.smethod_2(array));
				int[] array2;
				for (;;)
				{
					int num5 = Class3655.smethod_1(77);
					for (;;)
					{
						int num6;
						switch (num5)
						{
						case 0:
							goto IL_DE;
						case 1:
							goto IL_F7;
						case 2:
							goto IL_BA;
						case 3:
							array2 = Class3655.Class3656.smethod_3(class3657_1, class3653_, num + num2);
							goto IL_F7;
						case 4:
							goto IL_D8;
						case 5:
							num6++;
							goto IL_B5;
						}
						break;
						IL_BA:
						struct1343_0[num6].int_1 = array2[num6];
						num5 = Class3655.smethod_1(82);
						continue;
						IL_B5:
						if (num6 < num)
						{
							goto IL_BA;
						}
						goto IL_12E;
						IL_DE:
						if (num6 != 0)
						{
							goto IL_BA;
						}
						goto IL_B5;
						IL_D8:
						num6 = 0;
						goto IL_DE;
						IL_F7:
						struct1343_0 = new Struct1343[num];
						goto IL_D8;
					}
				}
				IL_12E:
				Class3650.smethod_3(struct1343_0);
				int num8;
				for (;;)
				{
					int num7 = Class3655.smethod_1(84);
					for (;;)
					{
						switch (num7)
						{
						case 0:
							struct1343_1 = new Struct1343[num2];
							goto IL_137;
						case 1:
							goto IL_13D;
						case 2:
							goto IL_19B;
						case 3:
							goto IL_183;
						case 4:
							goto IL_137;
						case 5:
							goto IL_1A4;
						}
						break;
						IL_13D:
						if (num8 != 0)
						{
							num7 = Class3655.smethod_1(77);
							continue;
						}
						goto IL_1A4;
						IL_137:
						num8 = 0;
						goto IL_13D;
					}
				}
				IL_183:
				struct1343_1[num8].int_1 = array2[num8 + num];
				IL_19B:
				num8++;
				IL_1A4:
				if (num8 >= num2)
				{
					Class3650.smethod_3(struct1343_1);
					return;
				}
				goto IL_183;
			}
			IL_8C:
			array[int_[num4]] = class3657_1.method_0(3);
			goto IL_81;
		}

		// Token: 0x060159F0 RID: 88560 RVA: 0x00720D60 File Offset: 0x0071EF60
		public static int[] smethod_3(Class3655.Class3657 class3657_1, Class3653 class3653_0, int int_4)
		{
			int[] array = new int[int_4];
			int i = 0;
			while (i < int_4)
			{
				int num = Class3655.Class3656.smethod_0(class3657_1, class3653_0);
				for (;;)
				{
					switch (Class3655.smethod_1(84))
					{
					case 0:
						goto IL_34;
					case 1:
						goto IL_105;
					case 2:
						goto IL_10C;
					}
				}
				IL_10C:
				i++;
				continue;
				IL_34:
				if (num >= 16)
				{
					if (num == 16)
					{
						int num2 = class3657_1.method_0(2) + 3;
						int num4;
						for (;;)
						{
							int num3 = Class3655.smethod_1(84);
							for (;;)
							{
								switch (num3)
								{
								case 0:
									num4 = 0;
									goto IL_52;
								case 1:
									goto IL_52;
								case 2:
									goto IL_90;
								case 3:
									goto IL_9E;
								}
								break;
								IL_52:
								if (num4 == 0)
								{
									goto IL_8B;
								}
								num3 = Class3655.smethod_1(83);
							}
						}
						IL_8B:
						if (num4 < num2)
						{
							goto IL_90;
						}
						i += num2 - 1;
						goto IL_10C;
						IL_9E:
						num4++;
						goto IL_8B;
						IL_90:
						array[i + num4] = array[i - 1];
						goto IL_9E;
					}
					if (num == 17)
					{
						for (;;)
						{
							switch (Class3655.smethod_1(80))
							{
							case 0:
								goto IL_DF;
							case 1:
								goto IL_D1;
							case 2:
								goto IL_10C;
							}
						}
						IL_DF:
						int num5;
						i += num5 - 1;
						goto IL_10C;
						IL_D1:
						num5 = class3657_1.method_0(3) + 3;
						goto IL_DF;
					}
					if (num == 18)
					{
						int num6 = class3657_1.method_0(7) + 11;
						i += num6 - 1;
						goto IL_10C;
					}
					goto IL_10C;
				}
				IL_105:
				array[i] = num;
				goto IL_10C;
			}
			return array;
		}

		// Token: 0x04012669 RID: 75369
		[NonSerialized]
		public Class3655.Class3658 Class3658_0 = new Class3655.Class3658(32769);

		// Token: 0x0401266A RID: 75370
		[NonSerialized]
		public Class3655.Class3657 Class3657_0;

		// Token: 0x0401266B RID: 75371
		[NonSerialized]
		public Class3654 Class3654_0;

		// Token: 0x0401266C RID: 75372
		[NonSerialized]
		public int Int_0 = -1;

		// Token: 0x0401266D RID: 75373
		[NonSerialized]
		public int Int_1 = -1;

		// Token: 0x0401266E RID: 75374
		[NonSerialized]
		public bool Bool_0;

		// Token: 0x0401266F RID: 75375
		[NonSerialized]
		public int Int_2;

		// Token: 0x04012670 RID: 75376
		[NonSerialized]
		public long Long_0;

		// Token: 0x04012671 RID: 75377
		[NonSerialized]
		public long Long_1;

		// Token: 0x04012672 RID: 75378
		[NonSerialized]
		public bool Bool_1;

		// Token: 0x04012673 RID: 75379
		[NonSerialized]
		public int Int_3;

		// Token: 0x04012674 RID: 75380
		[NonSerialized]
		public bool Bool_2;
	}

	// Token: 0x0200392C RID: 14636
	public class Class3657
	{
		// Token: 0x060159F1 RID: 88561 RVA: 0x002636FC File Offset: 0x002618FC
		public Class3657(Stream stream_1)
		{
			this.Stream_0 = stream_1;
		}

		// Token: 0x060159F2 RID: 88562 RVA: 0x00720E88 File Offset: 0x0071F088
		public int method_0(int int_2)
		{
			this.Long_0 += (long)int_2;
			for (int i = int_2 - (this.Int_1 - this.Int_0); i > 0; i -= 8)
			{
				this.Uint_0 |= checked((uint)this.Stream_0.ReadByte()) << this.Int_1;
				this.Int_1 += 8;
			}
			uint result = this.Uint_0 >> this.Int_0 & (1U << int_2) - 1U;
			this.Int_0 += int_2;
			if (this.Int_1 == this.Int_0)
			{
				this.Int_0 = 0;
				this.Int_1 = 0;
				this.Uint_0 = 0U;
				return (int)result;
			}
			if (this.Int_0 >= 8)
			{
				this.Uint_0 >>= this.Int_0;
				this.Int_1 -= this.Int_0;
				this.Int_0 = 0;
			}
			return (int)result;
		}

		// Token: 0x060159F3 RID: 88563 RVA: 0x00720F74 File Offset: 0x0071F174
		public void method_1()
		{
			if (this.Int_1 != this.Int_0)
			{
				this.Long_0 += (long)(this.Int_1 - this.Int_0);
			}
			this.Int_0 = 0;
			this.Int_1 = 0;
			this.Uint_0 = 0U;
		}

		// Token: 0x060159F4 RID: 88564 RVA: 0x00720FC0 File Offset: 0x0071F1C0
		public void method_2(byte[] byte_0, int int_2, int int_3)
		{
			int num = this.Stream_0.Read(byte_0, int_2, int_3);
			this.Long_0 += (long)((long)num << 3);
		}

		// Token: 0x04012675 RID: 75381
		[NonSerialized]
		public uint Uint_0;

		// Token: 0x04012676 RID: 75382
		[NonSerialized]
		public int Int_0;

		// Token: 0x04012677 RID: 75383
		[NonSerialized]
		public int Int_1;

		// Token: 0x04012678 RID: 75384
		[NonSerialized]
		public Stream Stream_0;

		// Token: 0x04012679 RID: 75385
		[NonSerialized]
		public long Long_0;
	}

	// Token: 0x0200392D RID: 14637
	public class Class3658
	{
		// Token: 0x060159F5 RID: 88565 RVA: 0x0026370B File Offset: 0x0026190B
		public Class3658(int int_2)
		{
			this.Int_1 = int_2;
			this.Byte_0 = new byte[int_2];
		}

		// Token: 0x060159F6 RID: 88566 RVA: 0x00720FF0 File Offset: 0x0071F1F0
		public void method_0(byte byte_1)
		{
			byte[] byte_2 = this.Byte_0;
			int int_ = this.Int_0;
			this.Int_0 = int_ + 1;
			byte_2[int_] = byte_1;
			if (this.Int_0 >= this.Int_1)
			{
				this.Int_0 = 0;
			}
			this.Long_0 += 1L;
		}

		// Token: 0x060159F7 RID: 88567 RVA: 0x00721044 File Offset: 0x0071F244
		public void method_1(byte[] byte_1, int int_2, int int_3)
		{
			this.Long_0 += (long)int_3;
			if (int_3 >= this.Int_1)
			{
				Array.Copy(byte_1, int_2, this.Byte_0, 0, this.Int_1);
				this.Int_0 = 0;
				return;
			}
			if (this.Int_0 + int_3 > this.Int_1)
			{
				int num = this.Int_1 - this.Int_0;
				int num3;
				for (;;)
				{
					int num2 = Class3655.smethod_1(83);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_B9;
						case 1:
							goto IL_66;
						case 2:
							num3 = this.Int_0 + int_3 - this.Int_1;
							goto IL_66;
						case 3:
							goto IL_A6;
						case 4:
							return;
						}
						break;
						IL_66:
						Array.Copy(byte_1, int_2, this.Byte_0, this.Int_0, num);
						num2 = Class3655.smethod_1(77);
					}
				}
				IL_A6:
				Array.Copy(byte_1, int_2 + num, this.Byte_0, 0, num3);
				IL_B9:
				this.Int_0 = num3;
				return;
			}
			Array.Copy(byte_1, int_2, this.Byte_0, this.Int_0, int_3);
			for (;;)
			{
				switch (Class3655.smethod_1(84))
				{
				case 0:
					goto IL_F3;
				case 1:
					goto IL_103;
				case 2:
					goto IL_113;
				}
			}
			IL_F3:
			this.Int_0 += int_3;
			IL_103:
			if (this.Int_0 != this.Int_1)
			{
				return;
			}
			IL_113:
			this.Int_0 = 0;
		}

		// Token: 0x060159F8 RID: 88568 RVA: 0x0072116C File Offset: 0x0071F36C
		public byte[] method_2(int int_2, int int_3)
		{
			byte[] array = new byte[int_3];
			if (this.Int_0 >= int_2)
			{
				Array.Copy(this.Byte_0, this.Int_0 - int_2, array, 0, int_3);
			}
			else
			{
				int num = int_2 - this.Int_0;
				for (;;)
				{
					int num2 = Class3655.smethod_1(83);
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_39;
						case 1:
							goto IL_51;
						case 2:
							if (num < int_3)
							{
								goto IL_39;
							}
							goto IL_8A;
						case 3:
							return array;
						}
						break;
						IL_51:
						Array.Copy(this.Byte_0, 0, array, num, int_3 - num);
						num2 = Class3655.smethod_1(77);
						continue;
						IL_39:
						Array.Copy(this.Byte_0, this.Int_1 - num, array, 0, num);
						goto IL_51;
					}
				}
				IL_8A:
				Array.Copy(this.Byte_0, this.Int_1 - num, array, 0, int_3);
			}
			return array;
		}

		// Token: 0x0401267A RID: 75386
		[NonSerialized]
		public byte[] Byte_0;

		// Token: 0x0401267B RID: 75387
		[NonSerialized]
		public int Int_0;

		// Token: 0x0401267C RID: 75388
		[NonSerialized]
		public int Int_1;

		// Token: 0x0401267D RID: 75389
		[NonSerialized]
		public long Long_0;
	}
}
