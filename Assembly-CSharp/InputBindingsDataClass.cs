using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using UnityEngine;

// Token: 0x02001386 RID: 4998
public class InputBindingsDataClass
{
	// Token: 0x06009FD6 RID: 40918 RVA: 0x004DFDE8 File Offset: 0x004DDFE8
	public void SetAxis(params GClass2409[] axisCombinations)
	{
		this.Gclass2409_0 = new GClass2409[(int)(((EAxis[])Enum.GetValues(typeof(EAxis))).Max<EAxis>() + 1)];
		for (int i = 0; i < axisCombinations.Length; i++)
		{
			this.Gclass2409_0[axisCombinations[i].IntAxis] = axisCombinations[i];
		}
	}

	// Token: 0x06009FD7 RID: 40919 RVA: 0x004DFE3C File Offset: 0x004DE03C
	public void SetCombinations(float doubleClickTimeout, params KeyBindingClass[] combinations)
	{
		this.Gclass2410_0 = new KeyBindingClass[(int)(((EGameKey[])Enum.GetValues(typeof(EGameKey))).Max<EGameKey>() + 1)];
		for (int i = 0; i < combinations.Length; i++)
		{
			this.Gclass2410_0[(int)combinations[i].GameKey] = combinations[i];
		}
	}

	// Token: 0x06009FD8 RID: 40920 RVA: 0x004DFE90 File Offset: 0x004DE090
	public void UpdateBindings(KeyGroup[] keyGroups, AxisGroup[] axisGroups, float doubleClickTimeout)
	{
		HashSet<GInterface241> hashSet = new HashSet<GInterface241>();
		HashSet<GInterface241> hashSet2 = new HashSet<GInterface241>();
		List<KeyBindingClass> list = new List<KeyBindingClass>();
		List<GClass2409> list2 = new List<GClass2409>();
		foreach (KeyGroup keyGroup in keyGroups)
		{
			KeyBindingClass keyBindingClass = this.Gclass2410_0[(int)keyGroup.keyName];
			if (keyBindingClass != null && keyGroup.PressTypeAvailable)
			{
				keyBindingClass.DoubleClickTimeout = doubleClickTimeout;
				List<GInterface240> list3 = new List<GInterface240>(4);
				foreach (InputSource inputSource in keyGroup.variants)
				{
					KeyBindingClass keyBindingClass2 = keyBindingClass.Clone();
					list3.Clear();
					foreach (KeyCode key in inputSource.keyCode)
					{
						GClass2412 key2 = GClass2412.GetKey(key, keyGroup.IgnorePool);
						key2.InUseBy = null;
						list3.Add(key2);
						hashSet.Add(key2);
					}
					if (!string.IsNullOrEmpty(inputSource.axisName))
					{
						GClass2407 axis = GClass2407.GetAxis(inputSource.axisName, inputSource.positiveAxis, inputSource.deadZone, inputSource.sensitivity);
						list3.Add(axis);
						hashSet2.Add(axis);
						hashSet.Add(axis.GetActualAxis());
					}
					if (list3.Count != 0)
					{
						keyBindingClass2.UpdateInput(list3, keyGroup.pressType);
						list.Add(keyBindingClass2);
					}
				}
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			if (list[j].OnSetKeys != null)
			{
				list[j].OnSetKeys(list[j], list);
			}
		}
		for (int k = 0; k < axisGroups.Length; k++)
		{
			InputBindingsDataClass.Class1886 @class = new InputBindingsDataClass.Class1886();
			if (axisGroups[k].pairs != null && axisGroups[k].pairs.Count != 0)
			{
				if (!axisGroups[k].pairs.All(new Func<AxisGroup.AxisPair, bool>(InputBindingsDataClass.Class1885.class1885_0.method_0)))
				{
					@class.axisCombination = this.Gclass2409_0[(int)axisGroups[k].axisName];
					if (@class.axisCombination != null)
					{
						List<GInterface240> list4 = new List<GInterface240>();
						List<List<GInterface240>> list5 = new List<List<GInterface240>>();
						HashSet<GInterface240> hashSet3 = new HashSet<GInterface240>();
						List<GInterface240> list6 = new List<GInterface240>();
						for (int l = 0; l < axisGroups[l].pairs.Count; l++)
						{
							AxisGroup.AxisPair axisPair = axisGroups[k].pairs[l];
							if (!axisPair.positive.IsEmpty || !axisPair.negative.IsEmpty)
							{
								hashSet3.Clear();
								list6.Clear();
								if (!string.IsNullOrEmpty(axisPair.positive.axisName))
								{
									GClass2407 axis2 = GClass2407.GetAxis(axisPair.positive.axisName, axisPair.positive.positiveAxis, axisPair.positive.deadZone, axisPair.positive.sensitivity);
									hashSet3.Add(axis2);
									hashSet.Add(axis2.GetActualAxis());
								}
								if (!string.IsNullOrEmpty(axisPair.negative.axisName))
								{
									GClass2407 axis2 = GClass2407.GetAxis(axisPair.negative.axisName, axisPair.negative.positiveAxis, axisPair.negative.deadZone, axisPair.negative.sensitivity);
									list6.Add(axis2);
									hashSet.Add(axis2.GetActualAxis());
								}
								if (axisPair.positive.keyCode != null && axisPair.positive.keyCode.Count > 0)
								{
									for (int m = 0; m < axisPair.positive.keyCode.Count; m++)
									{
										GClass2412 key3 = GClass2412.GetKey(axisPair.positive.keyCode[m], false);
										hashSet3.Add(key3);
										hashSet.Add(key3);
									}
								}
								if (axisPair.negative.keyCode != null && axisPair.negative.keyCode.Count > 0)
								{
									for (int n = 0; n < axisPair.negative.keyCode.Count; n++)
									{
										GClass2412 key4 = GClass2412.GetKey(axisPair.negative.keyCode[n], false);
										if (hashSet3.Contains(key4))
										{
											list4.Add(key4);
											hashSet3.Remove(key4);
										}
										else
										{
											list6.Add(key4);
										}
										hashSet.Add(key4);
									}
								}
								List<GInterface240> list7 = new List<GInterface240>();
								if (@class.axisCombination.Modificator != EGameKey.None)
								{
									IEnumerable<KeyBindingClass> source = list;
									Func<KeyBindingClass, bool> predicate;
									if ((predicate = @class.func_0) == null)
									{
										predicate = (@class.func_0 = new Func<KeyBindingClass, bool>(@class.method_0));
									}
									using (IEnumerator<KeyBindingClass> enumerator3 = source.Where(predicate).GetEnumerator())
									{
										while (enumerator3.MoveNext())
										{
											KeyBindingClass keyBindingClass3 = enumerator3.Current;
											list7.AddRange(keyBindingClass3.InputKeys);
											list5.Add(list7);
											list7 = new List<GInterface240>();
										}
										goto IL_4F9;
									}
									goto IL_4F0;
								}
								goto IL_4F0;
								IL_4F9:
								for (int num = 0; num < list5.Count; num++)
								{
									list7 = list5[num];
									GClass2409 gclass = @class.axisCombination.Clone();
									gclass.UpdateInput(hashSet3.ToArray<GInterface240>(), list6.ToArray(), list4, list7);
									list2.Add(gclass);
								}
								goto IL_549;
								IL_4F0:
								list5.Add(list7);
								goto IL_4F9;
							}
							IL_549:;
						}
					}
				}
			}
		}
		List<List<GClass2408>> list8 = new List<List<GClass2408>>();
		int num2 = list.Count + list2.Count;
		int num3 = 0;
		for (int num4 = 0; num4 < num2; num4++)
		{
			GClass2408 gclass2 = (num4 < list.Count) ? list[num4] : list2[num4 - list.Count];
			if (gclass2 != null)
			{
				int inputCount = gclass2.GetInputCount();
				while (list8.Count <= inputCount)
				{
					list8.Add(new List<GClass2408>());
				}
				if (gclass2 is KeyBindingClass && ((KeyBindingClass)gclass2).Type == EPressType.DoubleClick)
				{
					list8[inputCount].Insert(0, gclass2);
				}
				else
				{
					list8[inputCount].Add(gclass2);
				}
				num3++;
			}
		}
		this.Gclass2408_0 = new GClass2408[num3];
		int num5 = 0;
		for (int num6 = list8.Count - 1; num6 >= 0; num6--)
		{
			for (int num7 = 0; num7 < list8[num6].Count; num7++)
			{
				this.Gclass2408_0[num5] = list8[num6][num7];
				this.Gclass2408_0[num5].Order = num5;
				num5++;
			}
		}
		this.Gclass2409_1 = list2.ToArray();
		this.Ginterface241_0 = hashSet.ToArray<GInterface241>();
		this.Ginterface241_1 = hashSet2.ToArray<GInterface241>();
	}

	// Token: 0x06009FD9 RID: 40921 RVA: 0x004E0590 File Offset: 0x004DE790
	public void UpdateInput(List<ECommand> commands, float[] axis, float deltaTime)
	{
		if (this.Ginterface241_0 != null)
		{
			for (int i = 0; i < this.Ginterface241_0.Length; i++)
			{
				this.Ginterface241_0[i].Update();
			}
		}
		if (this.Ginterface241_1 != null)
		{
			for (int j = 0; j < this.Ginterface241_1.Length; j++)
			{
				this.Ginterface241_1[j].Update();
			}
		}
		if (this.Gclass2408_0 != null)
		{
			if (commands.Count > 0)
			{
				commands.Clear();
			}
			for (int k = 0; k < this.Gclass2408_0.Length; k++)
			{
				this.Ecommand_0 = this.Gclass2408_0[k].UpdateCommand(deltaTime);
				if (this.Ecommand_0 != ECommand.None)
				{
					commands.Add(this.Ecommand_0);
				}
			}
		}
		for (int l = 0; l < axis.Length; l++)
		{
			axis[l] = 0f;
		}
		if (this.Gclass2409_1 != null)
		{
			for (int m = 0; m < this.Gclass2409_1.Length; m++)
			{
				if (Mathf.Abs(axis[this.Gclass2409_1[m].IntAxis]) < 0.0001f)
				{
					axis[this.Gclass2409_1[m].IntAxis] = this.Gclass2409_1[m].GetValue();
				}
			}
		}
	}

	// Token: 0x040082AC RID: 33452
	[NonSerialized]
	public KeyBindingClass[] Gclass2410_0;

	// Token: 0x040082AD RID: 33453
	[NonSerialized]
	public GClass2409[] Gclass2409_0;

	// Token: 0x040082AE RID: 33454
	[NonSerialized]
	public GClass2408[] Gclass2408_0;

	// Token: 0x040082AF RID: 33455
	[NonSerialized]
	public GClass2409[] Gclass2409_1;

	// Token: 0x040082B0 RID: 33456
	[NonSerialized]
	public GInterface241[] Ginterface241_0;

	// Token: 0x040082B1 RID: 33457
	[NonSerialized]
	public GInterface241[] Ginterface241_1;

	// Token: 0x040082B2 RID: 33458
	[NonSerialized]
	public ECommand Ecommand_0;

	// Token: 0x02002D24 RID: 11556
	[CompilerGenerated]
	[Serializable]
	public class Class1885
	{
		// Token: 0x060132C6 RID: 78534 RVA: 0x002482B1 File Offset: 0x002464B1
		public bool method_0(AxisGroup.AxisPair axisPair)
		{
			return axisPair.positive.IsEmpty && axisPair.negative.IsEmpty;
		}

		// Token: 0x0400FC9B RID: 64667
		public static readonly InputBindingsDataClass.Class1885 class1885_0 = new InputBindingsDataClass.Class1885();

		// Token: 0x0400FC9C RID: 64668
		public static Func<AxisGroup.AxisPair, bool> func_0;
	}

	// Token: 0x02002D25 RID: 11557
	[CompilerGenerated]
	public class Class1886
	{
		// Token: 0x060132C8 RID: 78536 RVA: 0x002482D5 File Offset: 0x002464D5
		public bool method_0(KeyBindingClass keyCombination)
		{
			return keyCombination.GameKey == this.axisCombination.Modificator && keyCombination.InputKeys != null;
		}

		// Token: 0x0400FC9D RID: 64669
		public GClass2409 axisCombination;

		// Token: 0x0400FC9E RID: 64670
		public Func<KeyBindingClass, bool> func_0;
	}
}
