using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Serialization;

namespace ChartAndGraph
{
	// Token: 0x02000ED0 RID: 3792
	public abstract class AxisBase : ChartSettingItemBase, ISerializationCallbackReceiver
	{
		// Token: 0x17001070 RID: 4208
		// (get) Token: 0x060074F7 RID: 29943 RVA: 0x001C6569 File Offset: 0x001C4769
		// (set) Token: 0x060074F8 RID: 29944 RVA: 0x001C6571 File Offset: 0x001C4771
		public AxisFormat Format
		{
			get
			{
				return this.format;
			}
			set
			{
				this.format = value;
				this.RaiseOnChanged();
			}
		}

		// Token: 0x17001071 RID: 4209
		// (get) Token: 0x060074F9 RID: 29945 RVA: 0x001C6580 File Offset: 0x001C4780
		// (set) Token: 0x060074FA RID: 29946 RVA: 0x001C6588 File Offset: 0x001C4788
		public AutoFloat Depth
		{
			get
			{
				return this.depth;
			}
			set
			{
				this.depth = value;
				this.RaiseOnChanged();
			}
		}

		// Token: 0x17001072 RID: 4210
		// (get) Token: 0x060074FB RID: 29947 RVA: 0x001C6597 File Offset: 0x001C4797
		public ChartDivisionInfo MainDivisions
		{
			get
			{
				return this.mainDivisions;
			}
		}

		// Token: 0x17001073 RID: 4211
		// (get) Token: 0x060074FC RID: 29948 RVA: 0x001C659F File Offset: 0x001C479F
		public ChartDivisionInfo SubDivisions
		{
			get
			{
				return this.subDivisions;
			}
		}

		// Token: 0x060074FD RID: 29949 RVA: 0x00454C48 File Offset: 0x00452E48
		public AxisBase()
		{
			this.method_3();
		}

		// Token: 0x060074FE RID: 29950 RVA: 0x001C65A7 File Offset: 0x001C47A7
		public void method_3()
		{
			base.AddInnerItem(this.MainDivisions);
			base.AddInnerItem(this.SubDivisions);
		}

		// Token: 0x060074FF RID: 29951 RVA: 0x001C65C1 File Offset: 0x001C47C1
		public void ValidateProperties()
		{
			this.mainDivisions.ValidateProperites();
			this.subDivisions.ValidateProperites();
		}

		// Token: 0x06007500 RID: 29952 RVA: 0x001C65D9 File Offset: 0x001C47D9
		public void method_4(AnyChart parent, ChartOrientation orientation, float total, out float start, out float end)
		{
			start = 0f;
			end = total;
		}

		// Token: 0x06007501 RID: 29953 RVA: 0x001C65E7 File Offset: 0x001C47E7
		public void method_5(Interface7 mesh, float length, float offset)
		{
			if (length < 0f)
			{
				offset -= length;
			}
			mesh.Length = length;
			mesh.Offset = offset;
		}

		// Token: 0x06007502 RID: 29954 RVA: 0x00454C94 File Offset: 0x00452E94
		public void method_6(double scrollOffset, AnyChart parent, Transform parentTransform, ChartDivisionInfo info, Interface7 mesh, int group, ChartOrientation orientation, double gap, bool oppositeSide, double mainGap)
		{
			AxisBase.Class1064 @class = new AxisBase.Class1064();
			@class.parentSize = (double)((orientation == ChartOrientation.Vertical) ? ((IInternalUse)parent).InternalTotalHeight : ((IInternalUse)parent).InternalTotalWidth);
			GStruct159 a;
			GStruct159 a2;
			GStruct159 a3;
			this.method_7(parent, info, orientation, 0f, oppositeSide, out a, out a2, out a3);
			double num = (double)GClass1664.smethod_5(parent, orientation, info);
			double num2 = (double)GClass1664.smethod_6(parent, orientation, info);
			double num3 = (double)((orientation == ChartOrientation.Vertical) ? ((IInternalUse)parent).InternalTotalWidth : ((IInternalUse)parent).InternalTotalHeight);
			if (!info.MarkBackLength.Automatic)
			{
				num3 = (double)info.MarkBackLength.Value;
			}
			double num4 = Math.Abs(num2);
			if (num3 != 0.0 && num > 0.0)
			{
				num4 += Math.Abs(num3) + Math.Abs(num);
			}
			GStruct159 gstruct = a3 * (double)(info.MarkThickness * 0.5f);
			bool flag = ((IInternalUse)parent).InternalHasValues(this);
			double num5 = ((IInternalUse)parent).InternalMaxValue(this);
			double num6 = ((IInternalUse)parent).InternalMinValue(this);
			@class.range = num5 - num6;
			float num7 = this.Depth.Value;
			if (this.Depth.Automatic)
			{
				num7 = (float)((double)((IInternalUse)parent).InternalTotalDepth - num);
			}
			@class.startValue = scrollOffset + num6;
			double num8 = scrollOffset + num5 + double.Epsilon;
			Func<double, double> func = new Func<double, double>(@class.method_0);
			double num9 = gap - (scrollOffset - Math.Floor(scrollOffset / gap - double.Epsilon) * gap);
			double num10 = 0.0;
			if (mainGap > 0.0)
			{
				double num11 = mainGap - (scrollOffset - Math.Floor(scrollOffset / mainGap - double.Epsilon) * mainGap);
				num10 = scrollOffset + num6 + num11;
			}
			int num12 = 0;
			this.list_0.Clear();
			double num13 = @class.startValue + num9;
			foreach (double num14 in this.dictionary_0.Keys)
			{
				if (num14 > num8 || num14 < num13)
				{
					this.list_0.Add(num14);
				}
			}
			for (int i = 0; i < this.list_0.Count; i++)
			{
				this.dictionary_0.Remove(this.list_0[i]);
			}
			double num15 = num13;
			while (num15 <= num8)
			{
				num12++;
				if (num12 > 3000)
				{
					break;
				}
				if (mainGap <= 0.0)
				{
					goto IL_29F;
				}
				if (Math.Abs(num15 - num10) < 1E-05)
				{
					num10 += mainGap;
				}
				else
				{
					if (num15 > num10)
					{
						num10 += mainGap;
						goto IL_29F;
					}
					goto IL_29F;
				}
				IL_667:
				num15 += gap;
				continue;
				IL_29F:
				double num16 = func(num15);
				GStruct159 gstruct2 = a + a3 * num16;
				GStruct159 gstruct3 = gstruct + num2 * a2;
				gstruct2 -= gstruct;
				float num17 = 0f;
				Rect rect = GClass1664.smethod_11(new Rect((float)gstruct2.x, (float)gstruct2.y, (float)gstruct3.x, (float)gstruct3.y));
				this.method_5(mesh, (float)(-(float)num2 / num4), num17);
				num17 += Math.Abs(mesh.Length);
				mesh.AddXYRect(rect, group, num7);
				if (flag)
				{
					double num18 = Math.Round(num15 * 1000.0) / 1000.0;
					string text = "";
					int num19 = (int)Math.Round(num18);
					Dictionary<int, string> dictionary = (orientation == ChartOrientation.Horizontal) ? parent.HorizontalValueToStringMap : parent.VerticalValueToStringMap;
					if (Math.Abs(num18 - (double)num19) < 0.001 && dictionary.TryGetValue(num19, out text))
					{
						text = info.TextPrefix + text + info.TextSuffix;
					}
					else if (!this.dictionary_0.TryGetValue(num18, out text))
					{
						if (this.format == AxisFormat.Number)
						{
							text = ChartAdvancedSettings.Instance.FormatFractionDigits(info.FractionDigits, num18);
						}
						else
						{
							DateTime dateTime = EFTDateTimeClass.Now.AddDays(num18);
							AxisFormat axisFormat = this.format;
							if (axisFormat != AxisFormat.Date)
							{
								if (axisFormat == AxisFormat.DateTime)
								{
									text = Class1072.DateToDateTimeString(dateTime);
								}
								else
								{
									text = Class1072.DateToTimeString(dateTime);
								}
							}
							else
							{
								Debug.LogWarning(string.Concat(new string[]
								{
									Class1072.DateToDateString(dateTime),
									", date: ",
									dateTime.ToString(),
									", val: ",
									num18.ToString()
								}));
								text = Class1072.DateToDateString(dateTime);
							}
						}
						text = info.TextPrefix + text + info.TextSuffix;
						this.dictionary_0[num18] = text;
					}
					GStruct159 gstruct4 = new GStruct159(gstruct2.x, gstruct2.y);
					gstruct4 += a2 * (double)info.TextSeperation;
					AxisBase.Class1063 class2 = new AxisBase.Class1063();
					class2.interp = (float)(num16 / @class.parentSize);
					class2.info = info;
					class2.fractionDigits = info.FractionDigits;
					mesh.AddText(parent, info.TextPrefab, parentTransform, info.FontSize, info.FontSharpness, text, (float)gstruct4.x, (float)gstruct4.y, num7 + info.TextDepth, 0f, class2);
				}
				if (num <= 0.0)
				{
					goto IL_667;
				}
				if (orientation == ChartOrientation.Horizontal)
				{
					this.method_5(mesh, (float)(num / num4), num17);
					rect = GClass1664.smethod_11(new Rect((float)gstruct2.x, num7, (float)gstruct3.x, (float)num));
					mesh.AddXZRect(rect, group, (float)gstruct2.y);
				}
				else
				{
					this.method_5(mesh, (float)(-(float)num / num4), num17);
					rect = GClass1664.smethod_11(new Rect((float)gstruct2.y, num7, (float)gstruct3.y, (float)num));
					mesh.AddYZRect(rect, group, (float)gstruct2.x);
				}
				num17 += Math.Abs(mesh.Length);
				if (num3 != 0.0)
				{
					this.method_5(mesh, (float)(num3 / num4), num17);
					num17 += Math.Abs(mesh.Length);
					GStruct159 gstruct5 = gstruct + num3 * a2;
					Rect rect2 = GClass1664.smethod_11(new Rect((float)gstruct2.x, (float)gstruct2.y, (float)gstruct5.x, (float)gstruct5.y));
					mesh.AddXYRect(rect2, group, (float)((double)num7 + num));
					goto IL_667;
				}
				goto IL_667;
			}
		}

		// Token: 0x06007503 RID: 29955 RVA: 0x00455328 File Offset: 0x00453528
		public void method_7(AnyChart parent, ChartDivisionInfo info, ChartOrientation orientation, float scrollOffset, bool oppositeSide, out GStruct159 startPosition, out GStruct159 lengthDirection, out GStruct159 advanceDirection)
		{
			if (orientation == ChartOrientation.Horizontal)
			{
				advanceDirection = new GStruct159(1.0, 0.0);
				if (oppositeSide)
				{
					startPosition = new GStruct159((double)scrollOffset, (double)((IInternalUse)parent).InternalTotalHeight);
					lengthDirection = new GStruct159(0.0, -1.0);
					return;
				}
				startPosition = new GStruct159(0.0, 0.0);
				lengthDirection = new GStruct159(0.0, 1.0);
				return;
			}
			else
			{
				advanceDirection = new GStruct159(0.0, 1.0);
				if (oppositeSide)
				{
					startPosition = new GStruct159(0.0, 0.0);
					lengthDirection = new GStruct159(1.0, 0.0);
					return;
				}
				startPosition = new GStruct159((double)((IInternalUse)parent).InternalTotalWidth, (double)scrollOffset);
				lengthDirection = new GStruct159(-1.0, 0.0);
				return;
			}
		}

		// Token: 0x06007504 RID: 29956 RVA: 0x00455464 File Offset: 0x00453664
		public void method_8(double scrollOffset, AnyChart parent, Transform parentTransform, Interface7 mesh, ChartOrientation orientation)
		{
			int total = this.SubDivisions.Total;
			if (total <= 1)
			{
				return;
			}
			double num = ((IInternalUse)parent).InternalMaxValue(this);
			double num2 = ((IInternalUse)parent).InternalMinValue(this);
			double range = num - num2;
			double? num3 = this.method_9(parent, range);
			if (num3 == null)
			{
				return;
			}
			double gap = num3.Value / (double)total;
			mesh.Tile = GClass1664.smethod_16(this.SubDivisions.MaterialTiling);
			if ((this.SubDivisions.Alignment & ChartDivisionAligment.Opposite) == ChartDivisionAligment.Opposite)
			{
				this.method_6(scrollOffset, parent, parentTransform, this.SubDivisions, mesh, 0, orientation, gap, false, num3.Value);
			}
			if ((this.SubDivisions.Alignment & ChartDivisionAligment.Standard) == ChartDivisionAligment.Standard)
			{
				this.method_6(scrollOffset, parent, parentTransform, this.SubDivisions, mesh, 0, orientation, gap, true, num3.Value);
			}
		}

		// Token: 0x06007505 RID: 29957 RVA: 0x00455528 File Offset: 0x00453728
		public double? method_9(AnyChart parent, double range)
		{
			double value = (double)((ChartMainDivisionInfo)this.MainDivisions).UnitsPerDivision;
			if (((ChartMainDivisionInfo)this.MainDivisions).Messure == ChartDivisionInfo.DivisionMessure.TotalDivisions)
			{
				int total = ((ChartMainDivisionInfo)this.MainDivisions).Total;
				if (total <= 0)
				{
					return null;
				}
				value = range / (double)total;
			}
			return new double?(value);
		}

		// Token: 0x06007506 RID: 29958 RVA: 0x00455584 File Offset: 0x00453784
		public void method_10(double scrollOffset, AnyChart parent, Transform parentTransform, Interface7 mesh, ChartOrientation orientation)
		{
			double num = ((IInternalUse)parent).InternalMaxValue(this);
			double num2 = ((IInternalUse)parent).InternalMinValue(this);
			double range = num - num2;
			double? num3 = this.method_9(parent, range);
			if (num3 == null)
			{
				return;
			}
			mesh.Tile = GClass1664.smethod_16(this.MainDivisions.MaterialTiling);
			if ((this.MainDivisions.Alignment & ChartDivisionAligment.Opposite) == ChartDivisionAligment.Opposite)
			{
				this.method_6(scrollOffset, parent, parentTransform, this.MainDivisions, mesh, 0, orientation, num3.Value, false, -1.0);
			}
			if ((this.MainDivisions.Alignment & ChartDivisionAligment.Standard) == ChartDivisionAligment.Standard)
			{
				this.method_6(scrollOffset, parent, parentTransform, this.MainDivisions, mesh, 0, orientation, num3.Value, true, -1.0);
			}
		}

		// Token: 0x06007507 RID: 29959 RVA: 0x001C6606 File Offset: 0x001C4806
		public void OnBeforeSerialize()
		{
		}

		// Token: 0x06007508 RID: 29960 RVA: 0x001C6608 File Offset: 0x001C4808
		public void OnAfterDeserialize()
		{
			this.method_3();
		}

		// Token: 0x0400647E RID: 25726
		[SerializeField]
		private bool SimpleView = true;

		// Token: 0x0400647F RID: 25727
		[SerializeField]
		[Tooltip("the format of the axis labels. This can be either a number, time or date time. If the selected value is either DateTime or Time , user ChartDateUtillity to convert dates to double values that can be set to the graph")]
		private AxisFormat format;

		// Token: 0x04006480 RID: 25728
		[SerializeField]
		[Tooltip("the depth of the axis reltive to the chart position")]
		private AutoFloat depth;

		// Token: 0x04006481 RID: 25729
		[SerializeField]
		[Tooltip("The main divisions of the chart axis")]
		[FormerlySerializedAs("MainDivisions")]
		private ChartMainDivisionInfo mainDivisions = new ChartMainDivisionInfo();

		// Token: 0x04006482 RID: 25730
		[SerializeField]
		[Tooltip("The sub divisions of each main division")]
		[FormerlySerializedAs("SubDivisions")]
		private ChartSubDivisionInfo subDivisions = new ChartSubDivisionInfo();

		// Token: 0x04006483 RID: 25731
		private Dictionary<double, string> dictionary_0 = new Dictionary<double, string>();

		// Token: 0x04006484 RID: 25732
		private List<double> list_0 = new List<double>();

		// Token: 0x0200286A RID: 10346
		public class Class1063
		{
			// Token: 0x0400E848 RID: 59464
			public ChartDivisionInfo info;

			// Token: 0x0400E849 RID: 59465
			public float interp;

			// Token: 0x0400E84A RID: 59466
			public int fractionDigits;
		}

		// Token: 0x0200286B RID: 10347
		[CompilerGenerated]
		public class Class1064
		{
			// Token: 0x06011FFB RID: 73723 RVA: 0x0023B9FF File Offset: 0x00239BFF
			public double method_0(double x)
			{
				return (x - this.startValue) / this.range * this.parentSize;
			}

			// Token: 0x0400E84B RID: 59467
			public double startValue;

			// Token: 0x0400E84C RID: 59468
			public double range;

			// Token: 0x0400E84D RID: 59469
			public double parentSize;
		}
	}
}
