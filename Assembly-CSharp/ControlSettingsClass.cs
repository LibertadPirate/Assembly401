using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Bsg.GameSettings;
using EFT.InputSystem;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x0200133E RID: 4926
public class ControlSettingsClass : GClass1081<ControlSettingsClass>
{
	// Token: 0x17001762 RID: 5986
	// (set) Token: 0x06009E0C RID: 40460 RVA: 0x001E1057 File Offset: 0x001DF257
	[JsonProperty]
	public string SystemMessage
	{
		set
		{
			this.SystemMessageLocale = value;
		}
	}

	// Token: 0x17001763 RID: 5987
	// (get) Token: 0x06009E0D RID: 40461 RVA: 0x001E1060 File Offset: 0x001DF260
	// (set) Token: 0x06009E0E RID: 40462 RVA: 0x001E1068 File Offset: 0x001DF268
	[JsonIgnore]
	public string SystemMessageLocale { get; set; }

	// Token: 0x06009E0F RID: 40463 RVA: 0x004DBD84 File Offset: 0x004D9F84
	public ControlSettingsClass()
	{
		this.InvertedXAxis = base.method_2<bool>("Settings/Control/InvertedXAxis", false, null);
		this.InvertedYAxis = base.method_2<bool>("Settings/Control/InvertedYAxis", false, null);
		this.MouseSensitivity = base.method_2<float>("Settings/Control/MouseSensitivity", 0.7f, new Func<float, float>(ControlSettingsClass.Class1843.class1843_0.method_0));
		this.MouseAimingSensitivity = base.method_2<float>("Settings/Control/MouseAimingSensitivity", 0.5f, new Func<float, float>(ControlSettingsClass.Class1843.class1843_0.method_1));
		this.DoubleClickTimeout = base.method_2<float>("Settings/Control/DoubleClickTimeout", 0.3f, new Func<float, float>(ControlSettingsClass.Class1843.class1843_0.method_2));
		this.OpticSensitivity = base.method_2<float>("Settings/Control/OpticSensitivity", 1f, new Func<float, float>(ControlSettingsClass.Class1843.class1843_0.method_3));
		this.UserAxisBindings = base.method_6<AxisGroup>("Settings/Control/AxisBindings", new ListGameSetting<AxisGroup>.GDelegate37(AxisGroup.CopyItem), new ListGameSetting<AxisGroup>.GDelegate36(AxisGroup.EqualityCheck), new Func<List<AxisGroup>, List<AxisGroup>>(ControlSettingsClass.smethod_1));
		this.UserKeyBindings = base.method_6<KeyGroup>("Settings/Control/KeyBindings", new ListGameSetting<KeyGroup>.GDelegate37(KeyGroup.CopyItem), new ListGameSetting<KeyGroup>.GDelegate36(KeyGroup.EqualityCheck), new Func<List<KeyGroup>, List<KeyGroup>>(ControlSettingsClass.smethod_3));
	}

	// Token: 0x06009E10 RID: 40464 RVA: 0x004DBF08 File Offset: 0x004DA108
	public bool MergeAxisWithDefault(List<AxisGroup> defaultBindings)
	{
		List<AxisGroup> value = this.UserAxisBindings.Value;
		bool result = false;
		for (int i = value.Count - 1; i >= 0; i--)
		{
			if (ControlSettingsClass.smethod_0(defaultBindings, value[i].axisName) == null)
			{
				value.RemoveAt(i);
				result = true;
			}
		}
		for (int j = 0; j < defaultBindings.Count; j++)
		{
			AxisGroup axisGroup = defaultBindings[j];
			if (ControlSettingsClass.smethod_0(value, axisGroup.axisName) == null)
			{
				value.Insert(j, axisGroup);
				result = true;
			}
		}
		return result;
	}

	// Token: 0x06009E11 RID: 40465 RVA: 0x004DBF88 File Offset: 0x004DA188
	public static AxisGroup smethod_0(List<AxisGroup> axisBindings, EAxis axisName)
	{
		foreach (AxisGroup axisGroup in axisBindings)
		{
			if (axisGroup.axisName == axisName)
			{
				return axisGroup;
			}
		}
		return null;
	}

	// Token: 0x06009E12 RID: 40466 RVA: 0x004DBFE4 File Offset: 0x004DA1E4
	public static List<AxisGroup> smethod_1(List<AxisGroup> axisBindings)
	{
		foreach (AxisGroup axisGroup in axisBindings)
		{
			while (axisGroup.pairs.Count < 2)
			{
				axisGroup.pairs.Add(new AxisGroup.AxisPair
				{
					positive = new InputSource(),
					negative = new InputSource()
				});
			}
		}
		return axisBindings;
	}

	// Token: 0x06009E13 RID: 40467 RVA: 0x004DC064 File Offset: 0x004DA264
	[CanBeNull]
	public string GetBoundItemNames(EBoundItem boundItem)
	{
		switch (boundItem)
		{
		case EBoundItem.ItemG:
			return this.GetKeyName(EGameKey.ThrowGrenade);
		case EBoundItem.ItemV:
			return this.GetKeyName(EGameKey.Knife);
		case EBoundItem.Item1:
			return "1";
		case EBoundItem.Item2:
			return "2";
		case EBoundItem.Item3:
			return "3";
		case EBoundItem.Item4:
			return this.GetKeyName(EGameKey.Slot4);
		case EBoundItem.Item5:
			return this.GetKeyName(EGameKey.Slot5);
		case EBoundItem.Item6:
			return this.GetKeyName(EGameKey.Slot6);
		case EBoundItem.Item7:
			return this.GetKeyName(EGameKey.Slot7);
		case EBoundItem.Item8:
			return this.GetKeyName(EGameKey.Slot8);
		case EBoundItem.Item9:
			return this.GetKeyName(EGameKey.Slot9);
		case EBoundItem.Item10:
			return this.GetKeyName(EGameKey.Slot0);
		default:
			throw new ArgumentOutOfRangeException("boundItem", boundItem, null);
		}
	}

	// Token: 0x06009E14 RID: 40468 RVA: 0x004DC11C File Offset: 0x004DA31C
	[CanBeNull]
	public string GetKeyName(EGameKey key)
	{
		foreach (KeyGroup keyGroup in this.UserKeyBindings.Value)
		{
			if (keyGroup.keyName == key)
			{
				InputSource inputSource = keyGroup.variants.FirstOrDefault(new Func<InputSource, bool>(ControlSettingsClass.Class1843.class1843_0.method_4));
				if (inputSource != null)
				{
					return inputSource.ToString().Replace("\"", string.Empty);
				}
			}
		}
		return null;
	}

	// Token: 0x06009E15 RID: 40469 RVA: 0x004DC1C0 File Offset: 0x004DA3C0
	public KeyGroup[] GetAllKeyBindings()
	{
		KeyGroup keyGroup = null;
		KeyGroup keyGroup2 = null;
		foreach (KeyGroup keyGroup3 in this.UserKeyBindings.Value)
		{
			EGameKey keyName = keyGroup3.keyName;
			if (keyName != EGameKey.Shoot)
			{
				if (keyName == EGameKey.Aim)
				{
					keyGroup2 = keyGroup3;
				}
			}
			else
			{
				keyGroup = keyGroup3;
			}
		}
		this.List_1.Clear();
		if (keyGroup != null)
		{
			this.List_1.Add(KeyGroup.CreateFrom(keyGroup, EGameKey.HighThrow, EPressType.Continuous, true));
		}
		if (keyGroup2 != null)
		{
			this.List_1.Add(KeyGroup.CreateFrom(keyGroup2, EGameKey.LowThrow, EPressType.Continuous, true));
		}
		return this.UserKeyBindings.Value.Concat(ControlSettingsClass.ReservedKeys).Concat(this.List_1).ToArray<KeyGroup>();
	}

	// Token: 0x06009E16 RID: 40470 RVA: 0x004DC290 File Offset: 0x004DA490
	public bool MergeKeysWithDefault(List<KeyGroup> defaultBindings)
	{
		List<KeyGroup> value = this.UserKeyBindings.Value;
		bool flag = false;
		for (int i = value.Count - 1; i >= 0; i--)
		{
			EGameKey keyName = value[i].keyName;
			if (ControlSettingsClass.smethod_2(defaultBindings, keyName) == null || ControlSettingsClass.smethod_2(ControlSettingsClass.ReservedKeys, keyName) != null)
			{
				value.RemoveAt(i);
				flag = true;
			}
		}
		for (int j = 0; j < defaultBindings.Count; j++)
		{
			KeyGroup keyGroup = defaultBindings[j];
			KeyGroup keyGroup2 = ControlSettingsClass.smethod_2(value, keyGroup.keyName);
			if (keyGroup2 == null)
			{
				value.Insert(j, keyGroup);
				keyGroup2 = keyGroup;
				flag = true;
			}
			else if (keyGroup2.pressType != keyGroup.pressType && !keyGroup2.keyName.IsPressTypeSelectionAllowed())
			{
				keyGroup2.pressType = keyGroup.pressType;
				flag = true;
			}
			foreach (InputSource inputSource in keyGroup2.variants)
			{
				flag |= inputSource.Check(keyGroup2.keyName);
			}
		}
		return flag;
	}

	// Token: 0x06009E17 RID: 40471 RVA: 0x004DC3B8 File Offset: 0x004DA5B8
	public static KeyGroup smethod_2(IReadOnlyList<KeyGroup> keyBindings, EGameKey keyName)
	{
		for (int i = 0; i < keyBindings.Count; i++)
		{
			if (keyBindings[i].keyName == keyName)
			{
				return keyBindings[i];
			}
		}
		return null;
	}

	// Token: 0x06009E18 RID: 40472 RVA: 0x004DC3F0 File Offset: 0x004DA5F0
	public void CreateMergedControl(EGameKey mergedControl, EGameKey control1, EGameKey control2)
	{
		List<KeyGroup> value = this.UserKeyBindings.Value;
		this.method_8(mergedControl);
		List<InputSource> list = new List<InputSource>();
		KeyGroup group = ControlSettingsClass.smethod_2(value, control1);
		KeyGroup group2 = ControlSettingsClass.smethod_2(value, control2);
		foreach (ValueTuple<int, int> index in new ValueTuple<int, int>[]
		{
			new ValueTuple<int, int>(0, 0),
			new ValueTuple<int, int>(0, 1),
			new ValueTuple<int, int>(1, 0),
			new ValueTuple<int, int>(1, 1)
		})
		{
			InputSource item;
			if (ControlSettingsClass.smethod_4(group, group2, index, out item))
			{
				list.Add(item);
			}
		}
		KeyGroup item2 = new KeyGroup
		{
			keyName = mergedControl,
			variants = list,
			pressType = EPressType.Press
		};
		value.Add(item2);
	}

	// Token: 0x06009E19 RID: 40473 RVA: 0x004DC4C0 File Offset: 0x004DA6C0
	public void CreateControlWithAnotherPressType(GClass2387 value)
	{
		this.method_8(value.TargetKey);
		List<KeyGroup> value2 = this.UserKeyBindings.Value;
		KeyGroup keyGroup = ControlSettingsClass.smethod_2(value2, value.SourceKey);
		if (keyGroup != null && (value == null || value.EnableForSourcePressType.Contains(keyGroup.pressType)))
		{
			List<InputSource> variants = keyGroup.variants.Select(new Func<InputSource, InputSource>(ControlSettingsClass.Class1843.class1843_0.method_5)).ToList<InputSource>();
			KeyGroup item = new KeyGroup
			{
				keyName = value.TargetKey,
				variants = variants,
				pressType = value.NewPressType
			};
			value2.Add(item);
			return;
		}
	}

	// Token: 0x06009E1A RID: 40474 RVA: 0x004DC568 File Offset: 0x004DA768
	public void method_8(EGameKey toRemove)
	{
		List<KeyGroup> value = this.UserKeyBindings.Value;
		for (int i = 0; i < value.Count; i++)
		{
			if (value[i].keyName == toRemove)
			{
				value.RemoveAt(i);
				return;
			}
		}
	}

	// Token: 0x06009E1B RID: 40475 RVA: 0x004DC5AC File Offset: 0x004DA7AC
	public static List<KeyGroup> smethod_3(List<KeyGroup> keyBindings)
	{
		foreach (KeyGroup keyGroup in keyBindings)
		{
			while (keyGroup.variants.Count < 2)
			{
				keyGroup.variants.Add(new InputSource());
			}
		}
		return keyBindings;
	}

	// Token: 0x06009E1C RID: 40476 RVA: 0x001E1071 File Offset: 0x001DF271
	public override ControlSettingsClass Clone()
	{
		ControlSettingsClass controlSettingsClass = new ControlSettingsClass();
		controlSettingsClass.TakeSettingsFrom(this);
		return controlSettingsClass;
	}

	// Token: 0x06009E1E RID: 40478 RVA: 0x004DC8C8 File Offset: 0x004DAAC8
	[CompilerGenerated]
	public static bool smethod_4(KeyGroup group1, KeyGroup group2, [TupleElementNames(new string[]
	{
		"v1",
		"v2"
	})] ValueTuple<int, int> index, out InputSource result)
	{
		result = new InputSource();
		if (index.Item1 >= group1.variants.Count || index.Item2 >= group2.variants.Count || group1.variants[index.Item1].IsEmpty || group2.variants[index.Item2].IsEmpty)
		{
			return false;
		}
		InputSource inputSource = group1.variants[index.Item1];
		InputSource inputSource2 = group2.variants[index.Item2];
		if (inputSource.isAxis && inputSource2.isAxis)
		{
			return false;
		}
		ControlSettingsClass.smethod_5(inputSource, result);
		ControlSettingsClass.smethod_5(inputSource2, result);
		return true;
	}

	// Token: 0x06009E1F RID: 40479 RVA: 0x001E107F File Offset: 0x001DF27F
	[CompilerGenerated]
	public static void smethod_5(InputSource source, InputSource target)
	{
		if (source.isAxis)
		{
			target.isAxis = true;
			target.positiveAxis = source.positiveAxis;
			target.axisName = source.axisName;
		}
		target.keyCode.AddRange(source.keyCode);
	}

	// Token: 0x04008079 RID: 32889
	public const float MOUSE_SENS_MIN = 0.1f;

	// Token: 0x0400807A RID: 32890
	public const float MOUSE_SENS_MAX = 5f;

	// Token: 0x0400807B RID: 32891
	public const float DOUBLE_CLICK_MIN = 0.3f;

	// Token: 0x0400807C RID: 32892
	public const float DOUBLE_CLICK_MAX = 1f;

	// Token: 0x0400807D RID: 32893
	public const float OPTIC_SENSITIVITY_MIN = 1f;

	// Token: 0x0400807E RID: 32894
	public const float OPTIC_SENSITIVITY_MAX = 5f;

	// Token: 0x0400807F RID: 32895
	public static readonly IReadOnlyList<KeyGroup> ReservedKeys = new KeyGroup[]
	{
		KeyGroup.Create(EGameKey.F1, EPressType.Release, KeyCode.F1, null),
		KeyGroup.Create(EGameKey.DoubleF1, EPressType.DoubleClick, KeyCode.F1, null),
		KeyGroup.Create(EGameKey.F2, EPressType.Release, KeyCode.F2, null),
		KeyGroup.Create(EGameKey.DoubleF2, EPressType.DoubleClick, KeyCode.F2, null),
		KeyGroup.Create(EGameKey.F3, EPressType.Release, KeyCode.F3, null),
		KeyGroup.Create(EGameKey.DoubleF3, EPressType.DoubleClick, KeyCode.F3, null),
		KeyGroup.Create(EGameKey.F4, EPressType.Release, KeyCode.F4, null),
		KeyGroup.Create(EGameKey.DoubleF4, EPressType.DoubleClick, KeyCode.F4, null),
		KeyGroup.Create(EGameKey.F5, EPressType.Release, KeyCode.F5, null),
		KeyGroup.Create(EGameKey.DoubleF5, EPressType.DoubleClick, KeyCode.F5, null),
		KeyGroup.Create(EGameKey.F6, EPressType.Release, KeyCode.F6, null),
		KeyGroup.Create(EGameKey.DoubleF6, EPressType.DoubleClick, KeyCode.F6, null),
		KeyGroup.Create(EGameKey.F7, EPressType.Release, KeyCode.F7, null),
		KeyGroup.Create(EGameKey.DoubleF7, EPressType.DoubleClick, KeyCode.F7, null),
		KeyGroup.Create(EGameKey.F8, EPressType.Release, KeyCode.F8, null),
		KeyGroup.Create(EGameKey.DoubleF8, EPressType.DoubleClick, KeyCode.F8, null),
		KeyGroup.Create(EGameKey.F9, EPressType.Release, KeyCode.F9, null),
		KeyGroup.Create(EGameKey.DoubleF9, EPressType.DoubleClick, KeyCode.F9, null),
		KeyGroup.Create(EGameKey.F10, EPressType.Release, KeyCode.F10, null),
		KeyGroup.Create(EGameKey.DoubleF10, EPressType.DoubleClick, KeyCode.F10, null),
		KeyGroup.Create(EGameKey.F11, EPressType.Release, KeyCode.F11, null),
		KeyGroup.Create(EGameKey.DoubleF11, EPressType.DoubleClick, KeyCode.F11, null),
		KeyGroup.Create(EGameKey.F12, EPressType.Release, KeyCode.F12, null),
		KeyGroup.Create(EGameKey.DoubleF12, EPressType.DoubleClick, KeyCode.F12, null),
		KeyGroup.Create(EGameKey.Enter, EPressType.Press, KeyCode.Return, new KeyCode?(KeyCode.KeypadEnter)),
		KeyGroup.Create(EGameKey.Escape, EPressType.Press, KeyCode.Escape, null)
	};

	// Token: 0x04008080 RID: 32896
	public readonly GameSetting<bool> InvertedXAxis;

	// Token: 0x04008081 RID: 32897
	public readonly GameSetting<bool> InvertedYAxis;

	// Token: 0x04008082 RID: 32898
	public readonly GameSetting<float> MouseSensitivity;

	// Token: 0x04008083 RID: 32899
	public readonly GameSetting<float> MouseAimingSensitivity;

	// Token: 0x04008084 RID: 32900
	public readonly GameSetting<float> DoubleClickTimeout;

	// Token: 0x04008085 RID: 32901
	public readonly GameSetting<float> OpticSensitivity;

	// Token: 0x04008086 RID: 32902
	[JsonProperty("axisBindings")]
	public readonly ListGameSetting<AxisGroup> UserAxisBindings;

	// Token: 0x04008087 RID: 32903
	[JsonProperty("keyBindings")]
	public readonly ListGameSetting<KeyGroup> UserKeyBindings;

	// Token: 0x04008088 RID: 32904
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x04008089 RID: 32905
	[NonSerialized]
	public List<KeyGroup> List_1 = new List<KeyGroup>();

	// Token: 0x02002CEA RID: 11498
	[CompilerGenerated]
	[Serializable]
	public class Class1843
	{
		// Token: 0x06013228 RID: 78376 RVA: 0x00247DF5 File Offset: 0x00245FF5
		public float method_0(float value)
		{
			return Mathf.Clamp(value, 0.1f, 5f);
		}

		// Token: 0x06013229 RID: 78377 RVA: 0x00247E07 File Offset: 0x00246007
		public float method_1(float value)
		{
			return Mathf.Clamp(value, 0.1f, 5f);
		}

		// Token: 0x0601322A RID: 78378 RVA: 0x00247E19 File Offset: 0x00246019
		public float method_2(float value)
		{
			return Mathf.Clamp(value, 0.3f, 1f);
		}

		// Token: 0x0601322B RID: 78379 RVA: 0x00247E2B File Offset: 0x0024602B
		public float method_3(float value)
		{
			return Mathf.Clamp(value, 1f, 5f);
		}

		// Token: 0x0601322C RID: 78380 RVA: 0x00247E3D File Offset: 0x0024603D
		public bool method_4(InputSource keyVariant)
		{
			return !keyVariant.IsEmpty;
		}

		// Token: 0x0601322D RID: 78381 RVA: 0x00247E48 File Offset: 0x00246048
		public InputSource method_5(InputSource x)
		{
			return x.Clone();
		}

		// Token: 0x0400FC18 RID: 64536
		public static readonly ControlSettingsClass.Class1843 class1843_0 = new ControlSettingsClass.Class1843();

		// Token: 0x0400FC19 RID: 64537
		public static Func<float, float> func_0;

		// Token: 0x0400FC1A RID: 64538
		public static Func<float, float> func_1;

		// Token: 0x0400FC1B RID: 64539
		public static Func<float, float> func_2;

		// Token: 0x0400FC1C RID: 64540
		public static Func<float, float> func_3;

		// Token: 0x0400FC1D RID: 64541
		public static Func<InputSource, bool> func_4;

		// Token: 0x0400FC1E RID: 64542
		public static Func<InputSource, InputSource> func_5;
	}
}
