using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using UnityEngine;

namespace EFT.Weather
{
	// Token: 0x02001567 RID: 5479
	[CreateAssetMenu]
	public class FogRemapData : ScriptableObject
	{
		// Token: 0x17001A77 RID: 6775
		// (get) Token: 0x0600ADAC RID: 44460 RVA: 0x001EB621 File Offset: 0x001E9821
		public int HourCount
		{
			get
			{
				return this._hourCount;
			}
		}

		// Token: 0x17001A78 RID: 6776
		// (get) Token: 0x0600ADAD RID: 44461 RVA: 0x001EB629 File Offset: 0x001E9829
		public int OriginalFogValueCount
		{
			get
			{
				return this._originalFogValueCount;
			}
		}

		// Token: 0x140002AB RID: 683
		// (add) Token: 0x0600ADAE RID: 44462 RVA: 0x00508B28 File Offset: 0x00506D28
		// (remove) Token: 0x0600ADAF RID: 44463 RVA: 0x00508B60 File Offset: 0x00506D60
		public event Action OnChange
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x17001A79 RID: 6777
		// (get) Token: 0x0600ADB0 RID: 44464 RVA: 0x001EB631 File Offset: 0x001E9831
		public List<ValueTuple<int, int>> LastUsedForInterpolateRecords
		{
			get
			{
				return this.list_0;
			}
		}

		// Token: 0x0600ADB1 RID: 44465 RVA: 0x001EB639 File Offset: 0x001E9839
		public float GetHour(int index)
		{
			return this._fogRemapRecords[index * this._originalFogValueCount].Hour;
		}

		// Token: 0x0600ADB2 RID: 44466 RVA: 0x00508B98 File Offset: 0x00506D98
		public void SetHour(int index, float value)
		{
			for (int i = 0; i < this._originalFogValueCount; i++)
			{
				FogRemapRecord value2 = this._fogRemapRecords[index * this._originalFogValueCount + i];
				value2.Hour = value;
				this._fogRemapRecords[index * this._originalFogValueCount + i] = value2;
			}
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0600ADB3 RID: 44467 RVA: 0x00508BFC File Offset: 0x00506DFC
		public void method_0(float hour, out List<FogRemapRecord> left, out List<FogRemapRecord> right, out int leftHourIdx, out int rightHourIdx)
		{
			leftHourIdx = this._hourCount - 1;
			for (int i = this._hourCount - 1; i >= 0; i--)
			{
				if (this._fogRemapRecords[i * this._originalFogValueCount].Hour < hour)
				{
					leftHourIdx = i;
					IL_3F:
					rightHourIdx = (leftHourIdx + 1) % this._hourCount;
					left = this._fogRemapRecords.GetRange(leftHourIdx * this._originalFogValueCount, this._originalFogValueCount);
					right = this._fogRemapRecords.GetRange(rightHourIdx * this._originalFogValueCount, this._originalFogValueCount);
					return;
				}
			}
			goto IL_3F;
		}

		// Token: 0x0600ADB4 RID: 44468 RVA: 0x00508C94 File Offset: 0x00506E94
		public static bool smethod_0(float fog, List<FogRemapRecord> list, out FogRemapRecord low, out FogRemapRecord hi, out int lowFogIdx, out int hiFogIdx)
		{
			for (int i = 1; i < list.Count; i++)
			{
				if (list[i].OriginalFogValue > fog)
				{
					low = list[i - 1];
					hi = list[i];
					lowFogIdx = i - 1;
					hiFogIdx = i;
					return true;
				}
			}
			low = list[0];
			hi = list[0];
			hiFogIdx = 0;
			lowFogIdx = 0;
			return false;
		}

		// Token: 0x0600ADB5 RID: 44469 RVA: 0x00508D0C File Offset: 0x00506F0C
		public static float smethod_1(float fog, float hour, float lowFog, float highFog, float leftHour, float rightHour, float leftLow, float leftHigh, float rightLow, float rightHigh)
		{
			float num = (fog - lowFog) / (highFog - lowFog);
			float num2 = (hour - leftHour) / (rightHour - leftHour);
			float num3 = leftLow * (1f - num2) + rightLow * num2;
			float num4 = leftHigh * (1f - num2) + rightHigh * num2;
			return num3 * (1f - num) + num4 * num;
		}

		// Token: 0x0600ADB6 RID: 44470 RVA: 0x00508D58 File Offset: 0x00506F58
		public FogRemapRecord method_1(float fog, float hour, FogRemapRecord leftLow, FogRemapRecord leftHigh, FogRemapRecord rightLow, FogRemapRecord rightHigh)
		{
			return new FogRemapRecord
			{
				Hour = hour,
				OriginalFogValue = fog,
				NewFogValue = FogRemapData.smethod_1(fog, hour, leftLow.OriginalFogValue, rightHigh.OriginalFogValue, leftLow.Hour, rightHigh.Hour, leftLow.NewFogValue, leftHigh.NewFogValue, rightLow.NewFogValue, rightHigh.NewFogValue),
				ColorMultiplier = new Color(FogRemapData.smethod_1(fog, hour, leftLow.OriginalFogValue, rightHigh.OriginalFogValue, leftLow.Hour, rightHigh.Hour, leftLow.ColorMultiplier.r, leftHigh.ColorMultiplier.r, rightLow.ColorMultiplier.r, rightHigh.ColorMultiplier.r), FogRemapData.smethod_1(fog, hour, leftLow.OriginalFogValue, rightHigh.OriginalFogValue, leftLow.Hour, rightHigh.Hour, leftLow.ColorMultiplier.g, leftHigh.ColorMultiplier.g, rightLow.ColorMultiplier.g, rightHigh.ColorMultiplier.g), FogRemapData.smethod_1(fog, hour, leftLow.OriginalFogValue, rightHigh.OriginalFogValue, leftLow.Hour, rightHigh.Hour, leftLow.ColorMultiplier.b, leftHigh.ColorMultiplier.b, rightLow.ColorMultiplier.b, rightHigh.ColorMultiplier.b), FogRemapData.smethod_1(fog, hour, leftLow.OriginalFogValue, rightHigh.OriginalFogValue, leftLow.Hour, rightHigh.Hour, leftLow.ColorMultiplier.a, leftHigh.ColorMultiplier.a, rightLow.ColorMultiplier.a, rightHigh.ColorMultiplier.a)),
				DensityMultiplier = FogRemapData.smethod_1(fog, hour, leftLow.OriginalFogValue, rightHigh.OriginalFogValue, leftLow.Hour, rightHigh.Hour, leftLow.DensityMultiplier, leftHigh.DensityMultiplier, rightLow.DensityMultiplier, rightHigh.DensityMultiplier),
				DensityPower = FogRemapData.smethod_1(fog, hour, leftLow.OriginalFogValue, rightHigh.OriginalFogValue, leftLow.Hour, rightHigh.Hour, leftLow.DensityPower, leftHigh.DensityPower, rightLow.DensityPower, rightHigh.DensityPower),
				DensityBias = FogRemapData.smethod_1(fog, hour, leftLow.OriginalFogValue, rightHigh.OriginalFogValue, leftLow.Hour, rightHigh.Hour, leftLow.DensityBias, leftHigh.DensityBias, rightLow.DensityBias, rightHigh.DensityBias),
				GreyscaleLerpFactor = FogRemapData.smethod_1(fog, hour, leftLow.OriginalFogValue, rightHigh.OriginalFogValue, leftLow.Hour, rightHigh.Hour, leftLow.GreyscaleLerpFactor, leftHigh.GreyscaleLerpFactor, rightLow.GreyscaleLerpFactor, rightHigh.GreyscaleLerpFactor),
				SlicesDistribution = FogRemapData.smethod_1(fog, hour, leftLow.OriginalFogValue, rightHigh.OriginalFogValue, leftLow.Hour, rightHigh.Hour, leftLow.SlicesDistribution, leftHigh.SlicesDistribution, rightLow.SlicesDistribution, rightHigh.SlicesDistribution),
				FogSoftParticleScale = FogRemapData.smethod_1(fog, hour, leftLow.OriginalFogValue, rightHigh.OriginalFogValue, leftLow.Hour, rightHigh.Hour, leftLow.FogSoftParticleScale, leftHigh.FogSoftParticleScale, rightLow.FogSoftParticleScale, rightHigh.FogSoftParticleScale)
			};
		}

		// Token: 0x0600ADB7 RID: 44471 RVA: 0x005090A0 File Offset: 0x005072A0
		public float RemapFogValue(float fog, float hour, out FogRemapRecord interpolatedParameters)
		{
			this.list_0.Clear();
			if (fog < this._fogRemapRecords[0].OriginalFogValue)
			{
				List<FogRemapRecord> list;
				List<FogRemapRecord> list2;
				int item;
				int item2;
				this.method_0(hour, out list, out list2, out item, out item2);
				FogRemapRecord fogRemapRecord = list[0];
				FogRemapRecord leftHigh = list[1];
				FogRemapRecord rightLow = list2[0];
				FogRemapRecord rightHigh = list2[1];
				FogRemapRecord fogRemapRecord2 = this.method_1(fogRemapRecord.OriginalFogValue, hour, fogRemapRecord, leftHigh, rightLow, rightHigh);
				interpolatedParameters = fogRemapRecord2;
				fog = fog / fogRemapRecord.OriginalFogValue * fogRemapRecord.NewFogValue;
				interpolatedParameters.NewFogValue = fog;
				this.list_0.Add(new ValueTuple<int, int>(item, 0));
				this.list_0.Add(new ValueTuple<int, int>(item2, 0));
				return fog;
			}
			List<FogRemapRecord> list3;
			List<FogRemapRecord> list4;
			int item3;
			int item4;
			this.method_0(hour, out list3, out list4, out item3, out item4);
			FogRemapRecord leftLow;
			FogRemapRecord leftHigh2;
			int item5;
			int item6;
			FogRemapRecord rightLow2;
			FogRemapRecord rightHigh2;
			int item7;
			int item8;
			if (FogRemapData.smethod_0(fog, list3, out leftLow, out leftHigh2, out item5, out item6) && FogRemapData.smethod_0(fog, list4, out rightLow2, out rightHigh2, out item7, out item8))
			{
				FogRemapRecord fogRemapRecord3 = this.method_1(fog, hour, leftLow, leftHigh2, rightLow2, rightHigh2);
				interpolatedParameters = fogRemapRecord3;
				this.list_0.Add(new ValueTuple<int, int>(item3, item5));
				this.list_0.Add(new ValueTuple<int, int>(item3, item6));
				this.list_0.Add(new ValueTuple<int, int>(item4, item7));
				this.list_0.Add(new ValueTuple<int, int>(item4, item8));
				return fogRemapRecord3.NewFogValue;
			}
			interpolatedParameters = default(FogRemapRecord);
			return 0f;
		}

		// Token: 0x0600ADB8 RID: 44472 RVA: 0x00509218 File Offset: 0x00507418
		public int AddHour(float value)
		{
			int num = 0;
			while (num != this._hourCount && value > this.GetHour(num))
			{
				num++;
			}
			int num2 = (num == 0) ? 0 : (num - 1);
			int num3 = (num == this._hourCount) ? (this._hourCount - 1) : num;
			float t = (value - this.GetHour(num2)) / (this.GetHour(num3) - this.GetHour(num2));
			FogRemapRecord[] array = new FogRemapRecord[this._originalFogValueCount];
			for (int i = 0; i < this._originalFogValueCount; i++)
			{
				FogRemapRecord fogRemapRecord = this._fogRemapRecords[num2 * this._originalFogValueCount + i];
				FogRemapRecord fogRemapRecord2 = this._fogRemapRecords[num3 * this._originalFogValueCount + i];
				array[i] = new FogRemapRecord
				{
					Hour = value,
					OriginalFogValue = this.GetOriginalFogValue(i),
					NewFogValue = Mathf.Lerp(fogRemapRecord.NewFogValue, fogRemapRecord2.NewFogValue, t),
					ColorMultiplier = Color.Lerp(fogRemapRecord.ColorMultiplier, fogRemapRecord2.ColorMultiplier, t),
					DensityMultiplier = Mathf.Lerp(fogRemapRecord.DensityMultiplier, fogRemapRecord2.DensityMultiplier, t),
					DensityPower = Mathf.Lerp(fogRemapRecord.DensityPower, fogRemapRecord2.DensityPower, t),
					DensityBias = Mathf.Lerp(fogRemapRecord.DensityBias, fogRemapRecord2.DensityBias, t),
					GreyscaleLerpFactor = Mathf.Lerp(fogRemapRecord.GreyscaleLerpFactor, fogRemapRecord2.GreyscaleLerpFactor, t),
					SlicesDistribution = Mathf.Lerp(fogRemapRecord.SlicesDistribution, fogRemapRecord2.SlicesDistribution, t),
					FogSoftParticleScale = Mathf.Lerp(fogRemapRecord.FogSoftParticleScale, fogRemapRecord2.FogSoftParticleScale, t)
				};
			}
			this._fogRemapRecords.InsertRange(num * this._originalFogValueCount, array);
			this._hourCount++;
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			return num;
		}

		// Token: 0x0600ADB9 RID: 44473 RVA: 0x001EB653 File Offset: 0x001E9853
		public void RemoveHourAt(int index)
		{
			this._fogRemapRecords.RemoveRange(index * this._originalFogValueCount, this._originalFogValueCount);
			this._hourCount--;
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0600ADBA RID: 44474 RVA: 0x0050940C File Offset: 0x0050760C
		public int AddOriginalFogValue(float value)
		{
			int num = 0;
			while (num != this._originalFogValueCount && value > this.GetOriginalFogValue(num))
			{
				num++;
			}
			int num2 = (num == 0) ? 0 : (num - 1);
			int num3 = (num == this._originalFogValueCount) ? (this._originalFogValueCount - 1) : num;
			float t = (value - this.GetOriginalFogValue(num2)) / (this.GetOriginalFogValue(num3) - this.GetOriginalFogValue(num2));
			FogRemapRecord[] array = new FogRemapRecord[this._hourCount];
			for (int i = 0; i < this._hourCount; i++)
			{
				FogRemapRecord fogRemapRecord = this._fogRemapRecords[i * this._originalFogValueCount + num2];
				FogRemapRecord fogRemapRecord2 = this._fogRemapRecords[i * this._originalFogValueCount + num3];
				array[i] = new FogRemapRecord
				{
					Hour = this.GetHour(i),
					OriginalFogValue = value,
					NewFogValue = Mathf.Lerp(fogRemapRecord.NewFogValue, fogRemapRecord2.NewFogValue, t),
					ColorMultiplier = Color.Lerp(fogRemapRecord.ColorMultiplier, fogRemapRecord2.ColorMultiplier, t),
					DensityMultiplier = Mathf.Lerp(fogRemapRecord.DensityMultiplier, fogRemapRecord2.DensityMultiplier, t),
					DensityPower = Mathf.Lerp(fogRemapRecord.DensityPower, fogRemapRecord2.DensityPower, t),
					DensityBias = Mathf.Lerp(fogRemapRecord.DensityBias, fogRemapRecord2.DensityBias, t),
					GreyscaleLerpFactor = Mathf.Lerp(fogRemapRecord.GreyscaleLerpFactor, fogRemapRecord2.GreyscaleLerpFactor, t),
					SlicesDistribution = Mathf.Lerp(fogRemapRecord.SlicesDistribution, fogRemapRecord2.SlicesDistribution, t),
					FogSoftParticleScale = Mathf.Lerp(fogRemapRecord.FogSoftParticleScale, fogRemapRecord2.FogSoftParticleScale, t)
				};
			}
			this._originalFogValueCount++;
			for (int j = 0; j < this._hourCount; j++)
			{
				this._fogRemapRecords.Insert(j * this._originalFogValueCount + num, array[j]);
			}
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			return num;
		}

		// Token: 0x0600ADBB RID: 44475 RVA: 0x00509620 File Offset: 0x00507820
		public void RemoveOriginalFogValueAt(int index)
		{
			this._originalFogValueCount--;
			for (int i = 0; i < this._hourCount; i++)
			{
				this._fogRemapRecords.RemoveAt(i * this._originalFogValueCount + index);
			}
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0600ADBC RID: 44476 RVA: 0x001EB68C File Offset: 0x001E988C
		public float GetOriginalFogValue(int index)
		{
			return this._fogRemapRecords[index].OriginalFogValue;
		}

		// Token: 0x0600ADBD RID: 44477 RVA: 0x00509674 File Offset: 0x00507874
		public void SetOriginalFogValue(int index, float value)
		{
			for (int i = 0; i < this._hourCount; i++)
			{
				FogRemapRecord value2 = this._fogRemapRecords[i * this._originalFogValueCount + index];
				value2.OriginalFogValue = value;
				this._fogRemapRecords[i * this._originalFogValueCount + index] = value2;
			}
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0600ADBE RID: 44478 RVA: 0x001EB69F File Offset: 0x001E989F
		public FogRemapRecord GetRecord(int hourIndex, int originalForValueIndex)
		{
			return this._fogRemapRecords[hourIndex * this._originalFogValueCount + originalForValueIndex];
		}

		// Token: 0x0600ADBF RID: 44479 RVA: 0x001EB6B6 File Offset: 0x001E98B6
		public void SetRecord(int hourIndex, int originalForValueIndex, FogRemapRecord record)
		{
			this._fogRemapRecords[hourIndex * this._originalFogValueCount + originalForValueIndex] = record;
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x04008C27 RID: 35879
		[HideInInspector]
		[SerializeField]
		private int _hourCount = 6;

		// Token: 0x04008C28 RID: 35880
		[HideInInspector]
		[SerializeField]
		private int _originalFogValueCount = 4;

		// Token: 0x04008C29 RID: 35881
		[HideInInspector]
		[SerializeField]
		private List<FogRemapRecord> _fogRemapRecords = new List<FogRemapRecord>
		{
			new FogRemapRecord
			{
				Hour = 6.5f,
				OriginalFogValue = 0.0161f,
				NewFogValue = 0.0008f,
				ColorMultiplier = new Color(1f, 0.8396f, 0.8396f, 0.6549f),
				DensityMultiplier = 3.49f,
				DensityPower = 2.37f,
				DensityBias = 0.59f,
				GreyscaleLerpFactor = 1f,
				FogSoftParticleScale = 508f,
				SlicesDistribution = 1.27f
			},
			new FogRemapRecord
			{
				Hour = 6.5f,
				OriginalFogValue = 0.0361f,
				NewFogValue = 0.002f,
				ColorMultiplier = new Color(0.8584f, 0.8341f, 0.8341f, 0.7529f),
				DensityMultiplier = 2.42f,
				DensityPower = 1.68f,
				DensityBias = 0.59f,
				GreyscaleLerpFactor = 0f,
				FogSoftParticleScale = 508f,
				SlicesDistribution = 1.27f
			},
			new FogRemapRecord
			{
				Hour = 6.5f,
				OriginalFogValue = 0.1028f,
				NewFogValue = 0.0066f,
				ColorMultiplier = new Color(1f, 0.8341f, 0.8341f, 1f),
				DensityMultiplier = 2.19f,
				DensityPower = 1.39f,
				DensityBias = 0.59f,
				GreyscaleLerpFactor = 0f,
				FogSoftParticleScale = 800f,
				SlicesDistribution = 1.4f
			},
			new FogRemapRecord
			{
				Hour = 6.5f,
				OriginalFogValue = 0.255f,
				NewFogValue = 0.064f,
				ColorMultiplier = new Color(1f, 0.8341f, 0.8341f, 1f),
				DensityMultiplier = 2.19f,
				DensityPower = 1.39f,
				DensityBias = 0.59f,
				GreyscaleLerpFactor = 0f,
				FogSoftParticleScale = 1400f,
				SlicesDistribution = 1.68f
			},
			new FogRemapRecord
			{
				Hour = 7.5f,
				OriginalFogValue = 0.0161f,
				NewFogValue = 0.0007f,
				ColorMultiplier = new Color(1f, 1f, 1f, 0.6274f),
				DensityMultiplier = 3.49f,
				DensityPower = 2.37f,
				DensityBias = 0.59f,
				GreyscaleLerpFactor = 0f,
				FogSoftParticleScale = 508f,
				SlicesDistribution = 1.27f
			},
			new FogRemapRecord
			{
				Hour = 7.5f,
				OriginalFogValue = 0.0361f,
				NewFogValue = 0.002f,
				ColorMultiplier = new Color(1f, 1f, 1f, 0.9294f),
				DensityMultiplier = 3.49f,
				DensityPower = 2.37f,
				DensityBias = 0.59f,
				GreyscaleLerpFactor = 0f,
				FogSoftParticleScale = 508f,
				SlicesDistribution = 1.17f
			},
			new FogRemapRecord
			{
				Hour = 7.5f,
				OriginalFogValue = 0.1028f,
				NewFogValue = 0.0066f,
				ColorMultiplier = new Color(1f, 1f, 1f, 1f),
				DensityMultiplier = 0.66f,
				DensityPower = -0.34f,
				DensityBias = 0.59f,
				GreyscaleLerpFactor = 1f,
				FogSoftParticleScale = 800f,
				SlicesDistribution = 1.4f
			},
			new FogRemapRecord
			{
				Hour = 7.5f,
				OriginalFogValue = 0.255f,
				NewFogValue = 0.064f,
				ColorMultiplier = new Color(0.5943f, 0.5943f, 0.5943f, 1f),
				DensityMultiplier = 0.66f,
				DensityPower = -0.34f,
				DensityBias = 0f,
				GreyscaleLerpFactor = 0.517f,
				FogSoftParticleScale = 1400f,
				SlicesDistribution = 1.68f
			},
			new FogRemapRecord
			{
				Hour = 9.2f,
				OriginalFogValue = 0.0161f,
				NewFogValue = 0.0008f,
				ColorMultiplier = new Color(1f, 1f, 1f, 0.698f),
				DensityMultiplier = 3.49f,
				DensityPower = 2.37f,
				DensityBias = 0.59f,
				GreyscaleLerpFactor = 1f,
				FogSoftParticleScale = 508f,
				SlicesDistribution = 1.17f
			},
			new FogRemapRecord
			{
				Hour = 9.2f,
				OriginalFogValue = 0.0361f,
				NewFogValue = 0.002f,
				ColorMultiplier = new Color(1f, 1f, 1f, 0.6392f),
				DensityMultiplier = 0.51f,
				DensityPower = 1.9f,
				DensityBias = 0f,
				GreyscaleLerpFactor = 1f,
				FogSoftParticleScale = 800f,
				SlicesDistribution = 1f
			},
			new FogRemapRecord
			{
				Hour = 9.2f,
				OriginalFogValue = 0.1028f,
				NewFogValue = 0.066f,
				ColorMultiplier = new Color(0.5566f, 0.5566f, 0.5566f, 1f),
				DensityMultiplier = 0.44f,
				DensityPower = 1.07f,
				DensityBias = 0f,
				GreyscaleLerpFactor = 1f,
				FogSoftParticleScale = 1400f,
				SlicesDistribution = 1.31f
			},
			new FogRemapRecord
			{
				Hour = 9.2f,
				OriginalFogValue = 0.255f,
				NewFogValue = 0.064f,
				ColorMultiplier = new Color(0.5566f, 0.5566f, 0.5566f, 1f),
				DensityMultiplier = 1.23f,
				DensityPower = 1.07f,
				DensityBias = 0f,
				GreyscaleLerpFactor = 0.74f,
				FogSoftParticleScale = 1400f,
				SlicesDistribution = 1.54f
			},
			new FogRemapRecord
			{
				Hour = 17.6f,
				OriginalFogValue = 0.0161f,
				NewFogValue = 0.0008f,
				ColorMultiplier = new Color(1f, 1f, 1f, 0.4705f),
				DensityMultiplier = 3.49f,
				DensityPower = 2.37f,
				DensityBias = 0.59f,
				GreyscaleLerpFactor = 1f,
				FogSoftParticleScale = 508f,
				SlicesDistribution = 1.27f
			},
			new FogRemapRecord
			{
				Hour = 17.6f,
				OriginalFogValue = 0.0361f,
				NewFogValue = 0.002f,
				ColorMultiplier = new Color(1f, 1f, 1f, 1f),
				DensityMultiplier = 1.36f,
				DensityPower = 1.5f,
				DensityBias = 0.59f,
				GreyscaleLerpFactor = 1f,
				FogSoftParticleScale = 508f,
				SlicesDistribution = 1.27f
			},
			new FogRemapRecord
			{
				Hour = 17.6f,
				OriginalFogValue = 0.1028f,
				NewFogValue = 0.0066f,
				ColorMultiplier = new Color(1f, 1f, 1f, 1f),
				DensityMultiplier = 0.6f,
				DensityPower = -0.15f,
				DensityBias = 0f,
				GreyscaleLerpFactor = 1f,
				FogSoftParticleScale = 800f,
				SlicesDistribution = 1.4f
			},
			new FogRemapRecord
			{
				Hour = 17.6f,
				OriginalFogValue = 0.255f,
				NewFogValue = 0.064f,
				ColorMultiplier = new Color(1f, 1f, 1f, 0.4705f),
				DensityMultiplier = 0.46f,
				DensityPower = -1.54f,
				DensityBias = 0f,
				GreyscaleLerpFactor = 1f,
				FogSoftParticleScale = 1400f,
				SlicesDistribution = 1.68f
			},
			new FogRemapRecord
			{
				Hour = 19.5f,
				OriginalFogValue = 0.0161f,
				NewFogValue = 0.0009f,
				ColorMultiplier = new Color(0.8679f, 0.8106f, 0.7532f, 0.6823f),
				DensityMultiplier = 3.49f,
				DensityPower = 2.37f,
				DensityBias = 0.59f,
				GreyscaleLerpFactor = 0f,
				FogSoftParticleScale = 508f,
				SlicesDistribution = 1.27f
			},
			new FogRemapRecord
			{
				Hour = 19.5f,
				OriginalFogValue = 0.0361f,
				NewFogValue = 0.002f,
				ColorMultiplier = new Color(0.8679f, 0.8106f, 0.7532f, 1f),
				DensityMultiplier = 0.25f,
				DensityPower = 0.59f,
				DensityBias = 0f,
				GreyscaleLerpFactor = 0f,
				FogSoftParticleScale = 508f,
				SlicesDistribution = 1.27f
			},
			new FogRemapRecord
			{
				Hour = 19.5f,
				OriginalFogValue = 0.1028f,
				NewFogValue = 0.0066f,
				ColorMultiplier = new Color(0.5f, 0.4886f, 0.4764f, 1f),
				DensityMultiplier = 0.26f,
				DensityPower = 0.25f,
				DensityBias = 1.2f,
				GreyscaleLerpFactor = 0f,
				FogSoftParticleScale = 800f,
				SlicesDistribution = 1.4f
			},
			new FogRemapRecord
			{
				Hour = 19.5f,
				OriginalFogValue = 0.255f,
				NewFogValue = 0.064f,
				ColorMultiplier = new Color(0.5f, 0.4886f, 0.4764f, 1f),
				DensityMultiplier = 0.26f,
				DensityPower = -3.26f,
				DensityBias = 0f,
				GreyscaleLerpFactor = 0f,
				FogSoftParticleScale = 1400f,
				SlicesDistribution = 1.68f
			},
			new FogRemapRecord
			{
				Hour = 21.2f,
				OriginalFogValue = 0.0161f,
				NewFogValue = 0.0008f,
				ColorMultiplier = new Color(1f, 1f, 1f, 0.7254f),
				DensityMultiplier = 3.49f,
				DensityPower = 2.37f,
				DensityBias = 0f,
				GreyscaleLerpFactor = 0f,
				FogSoftParticleScale = 508f,
				SlicesDistribution = 1.27f
			},
			new FogRemapRecord
			{
				Hour = 21.2f,
				OriginalFogValue = 0.0361f,
				NewFogValue = 0.002f,
				ColorMultiplier = new Color(0.8396f, 0.8158f, 0.8158f, 1f),
				DensityMultiplier = 0.26f,
				DensityPower = 0.25f,
				DensityBias = 0f,
				GreyscaleLerpFactor = 0f,
				FogSoftParticleScale = 508f,
				SlicesDistribution = 1.27f
			},
			new FogRemapRecord
			{
				Hour = 21.2f,
				OriginalFogValue = 0.1028f,
				NewFogValue = 0.0066f,
				ColorMultiplier = new Color(0.5754f, 0.5374f, 0.5374f, 1f),
				DensityMultiplier = 1.42f,
				DensityPower = 0.41f,
				DensityBias = 0f,
				GreyscaleLerpFactor = 0f,
				FogSoftParticleScale = 800f,
				SlicesDistribution = 1.4f
			},
			new FogRemapRecord
			{
				Hour = 21.2f,
				OriginalFogValue = 0.255f,
				NewFogValue = 0.064f,
				ColorMultiplier = new Color(0.4245f, 0.4245f, 0.4245f, 1f),
				DensityMultiplier = 1.41f,
				DensityPower = -2.86f,
				DensityBias = 0f,
				GreyscaleLerpFactor = 0f,
				FogSoftParticleScale = 1400f,
				SlicesDistribution = 1.68f
			}
		};

		// Token: 0x04008C2A RID: 35882
		[CompilerGenerated]
		private Action action_0;

		// Token: 0x04008C2B RID: 35883
		private List<ValueTuple<int, int>> list_0 = new List<ValueTuple<int, int>>();
	}
}
