using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InputSystem;
using UnityEngine;

namespace EFT.UI.Tutorial
{
	// Token: 0x02001F8D RID: 8077
	public class KeyBannerGenerator : MonoBehaviour
	{
		// Token: 0x0600F8E5 RID: 63717 RVA: 0x005F267C File Offset: 0x005F087C
		public KeyBindingBannerView GetKeyBindingBanner(Transform container)
		{
			KeyBanner keyBanner = this.Banners[UnityEngine.Random.Range(0, this.Banners.Length)];
			List<GClass3845> list = new List<GClass3845>();
			foreach (KeyCombination keyCombination in keyBanner.Keys)
			{
				try
				{
					GClass3845 item = this.method_1(keyCombination);
					list.Add(item);
				}
				catch (NullReferenceException)
				{
					Debug.LogError("Unable to add tutorial key [" + keyCombination.LocalizationKey + "]");
				}
			}
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.KeyBindingBannerView.gameObject, container);
			gameObject.SetActive(true);
			KeyBindingBannerView component = gameObject.GetComponent<KeyBindingBannerView>();
			component.method_0(list.ToArray());
			return component;
		}

		// Token: 0x0600F8E6 RID: 63718 RVA: 0x005F2728 File Offset: 0x005F0928
		public GClass3844 method_0(KeyCode keyCode, string axisName = "")
		{
			string text = GClass2376.GetKeyNameAlias(keyCode);
			Sprite sprite = this.method_3(keyCode, text, axisName);
			if (this.hashSet_0.Contains(keyCode))
			{
				text = string.Empty;
			}
			return new GClass3844(sprite, text);
		}

		// Token: 0x0600F8E7 RID: 63719 RVA: 0x005F2760 File Offset: 0x005F0960
		public GClass3845 method_1(KeyCombination keyCombination)
		{
			KeyBannerGenerator.Class3189 @class = new KeyBannerGenerator.Class3189();
			@class.keyCombination = keyCombination;
			ControlSettingsClass settings = Singleton<SharedGameSettingsClass>.Instance.Control.Settings;
			List<GClass3844> list = new List<GClass3844>();
			bool flag = false;
			IEnumerable<KeyGroup> source = settings.UserKeyBindings.Value.Concat(ControlSettingsClass.ReservedKeys);
			for (int i = 0; i < @class.keyCombination.Keys.Length; i++)
			{
				KeyBannerGenerator.Class3190 class2 = new KeyBannerGenerator.Class3190();
				if (i != 0)
				{
					list.Add(new GClass3844(this.KeyComma));
				}
				class2.key = @class.keyCombination.Keys[i];
				KeyGroup keyGroup = source.FirstOrDefault(new Func<KeyGroup, bool>(class2.method_0));
				if (keyGroup == null)
				{
					Debug.LogWarningFormat("Can't get key binding from settings {0}", new object[]
					{
						class2.key
					});
				}
				else
				{
					if (keyGroup.variants != null)
					{
						if (!keyGroup.variants.All(new Func<InputSource, bool>(KeyBannerGenerator.Class3188.class3188_0.method_0)))
						{
							InputSource inputSource = keyGroup.variants.FirstOrDefault(new Func<InputSource, bool>(KeyBannerGenerator.Class3188.class3188_0.method_1));
							if (@class.keyCombination.Keys.Length > 1)
							{
								string axisName = inputSource.axisName;
								if (axisName != null && axisName.Contains("Mouse Scroll") && i == 0)
								{
									KeyBannerGenerator.Class3191 class3 = new KeyBannerGenerator.Class3191();
									class3.secondKey = @class.keyCombination.Keys[i + 1];
									KeyGroup keyGroup2 = source.FirstOrDefault(new Func<KeyGroup, bool>(class3.method_0));
									if (keyGroup2 != null)
									{
										InputSource inputSource2 = keyGroup2.variants.FirstOrDefault(new Func<InputSource, bool>(KeyBannerGenerator.Class3188.class3188_0.method_2));
										if (inputSource2 != null)
										{
											if (inputSource2.axisName.Contains("Mouse Scroll"))
											{
												flag = true;
											}
										}
										else
										{
											Debug.LogWarningFormat("Settings key variants is null {0}", new object[]
											{
												class2.key
											});
										}
									}
									else
									{
										Debug.LogWarningFormat("Can't get key binding from settings {0}", new object[]
										{
											class2.key
										});
									}
								}
							}
							if (inputSource.isAxis)
							{
								GClass3844 item = this.method_0(KeyCode.None, inputSource.axisName);
								list.Add(item);
							}
							for (int j = 0; j < inputSource.keyCode.Count; j++)
							{
								if (j > 0)
								{
									GClass3844 item2 = new GClass3844(this.KeyPlus);
									list.Add(item2);
								}
								GClass3844 item3 = this.method_0(inputSource.keyCode[j], "");
								list.Add(item3);
								if (keyGroup.pressType == EPressType.DoubleClick)
								{
									GClass3844 item4 = new GClass3844(this.KeyPlus);
									list.Add(item4);
									list.Add(item3);
								}
							}
							if (!flag)
							{
								goto IL_2D7;
							}
							break;
						}
					}
					Debug.LogWarningFormat("Settings key variants is null {0}", new object[]
					{
						class2.key
					});
				}
				IL_2D7:;
			}
			List<AxisGroup> value = settings.UserAxisBindings.Value;
			if (@class.keyCombination.Axis != null && (@class.keyCombination.Axis.UseNegativeAxis || @class.keyCombination.Axis.UsePositiveAxis))
			{
				AxisGroup axisGroup = value.FirstOrDefault(new Func<AxisGroup, bool>(@class.method_0));
				if (axisGroup != null)
				{
					if (@class.keyCombination.Axis.UsePositiveAxis != @class.keyCombination.Axis.UseNegativeAxis)
					{
						AxisGroup.AxisPair axisPair = axisGroup.pairs.FirstOrDefault<AxisGroup.AxisPair>();
						if (axisPair != null)
						{
							InputSource axisInput = axisPair.positive;
							if (@class.keyCombination.Axis.UseNegativeAxis)
							{
								axisInput = axisPair.negative;
							}
							this.method_2(axisInput, list);
						}
						else
						{
							Debug.LogWarningFormat("Can't get first axis pair variant from settings {0}", new object[]
							{
								@class.keyCombination.Axis.AxisPairName
							});
						}
					}
					else
					{
						AxisGroup.AxisPair axisPair2 = axisGroup.pairs.FirstOrDefault<AxisGroup.AxisPair>();
						if (axisPair2 != null)
						{
							this.method_2(axisPair2.positive, list);
							GClass3844 item5 = new GClass3844(this.KeyComma);
							list.Add(item5);
							this.method_2(axisPair2.negative, list);
						}
						else
						{
							Debug.LogWarningFormat("Can't get first axis pair variant from settings {0}", new object[]
							{
								@class.keyCombination.Axis.AxisPairName
							});
						}
					}
				}
				else
				{
					Debug.LogWarningFormat("Can't get axis binding from settings {0}", new object[]
					{
						@class.keyCombination.Axis.AxisPairName
					});
				}
			}
			string text = LocaleManagerClass.LocaleManagerClass.method_4(@class.keyCombination.LocalizationKey);
			if (flag)
			{
				text = LocaleManagerClass.LocaleManagerClass.method_4("KeyCombination_ScrollDescribe") + text;
			}
			return new GClass3845(list.ToArray(), text);
		}

		// Token: 0x0600F8E8 RID: 63720 RVA: 0x005F2C28 File Offset: 0x005F0E28
		public void method_2(InputSource axisInput, List<GClass3844> keys)
		{
			if (!string.IsNullOrEmpty(axisInput.axisName))
			{
				GClass3844 item = this.method_0(KeyCode.None, axisInput.axisName);
				keys.Add(item);
			}
			for (int i = 0; i < axisInput.keyCode.Count; i++)
			{
				if (i != 0 || !string.IsNullOrEmpty(axisInput.axisName))
				{
					GClass3844 item2 = new GClass3844(this.KeyPlus);
					keys.Add(item2);
				}
				GClass3844 item3 = this.method_0(axisInput.keyCode[i], "");
				keys.Add(item3);
			}
		}

		// Token: 0x0600F8E9 RID: 63721 RVA: 0x005F2CB0 File Offset: 0x005F0EB0
		public Sprite method_3(KeyCode keyCode, string keyAlias, string axisName = "")
		{
			Sprite result = this.KeySmall;
			if (keyAlias.Length > 1)
			{
				result = this.KeyBig;
			}
			switch (keyCode)
			{
			case KeyCode.Mouse0:
				result = this.KeyMouseLeft;
				break;
			case KeyCode.Mouse1:
				result = this.KeyMouseRight;
				break;
			case KeyCode.Mouse2:
				result = this.KeyMouseMiddle;
				break;
			}
			if (!string.IsNullOrEmpty(axisName) && axisName.Contains("Mouse Scroll"))
			{
				result = this.KeyMouseMiddle;
			}
			return result;
		}

		// Token: 0x0400BECE RID: 48846
		public KeyBanner[] Banners;

		// Token: 0x0400BECF RID: 48847
		public KeyBindingBannerView KeyBindingBannerView;

		// Token: 0x0400BED0 RID: 48848
		private readonly HashSet<KeyCode> hashSet_0 = new HashSet<KeyCode>
		{
			KeyCode.Mouse0,
			KeyCode.Mouse1,
			KeyCode.Mouse2
		};

		// Token: 0x0400BED1 RID: 48849
		public Sprite KeyBig;

		// Token: 0x0400BED2 RID: 48850
		public Sprite KeyComma;

		// Token: 0x0400BED3 RID: 48851
		public Sprite KeyMouseBoth;

		// Token: 0x0400BED4 RID: 48852
		public Sprite KeyMouseLeft;

		// Token: 0x0400BED5 RID: 48853
		public Sprite KeyMouseMiddle;

		// Token: 0x0400BED6 RID: 48854
		public Sprite KeyMouseRight;

		// Token: 0x0400BED7 RID: 48855
		public Sprite KeyPlus;

		// Token: 0x0400BED8 RID: 48856
		public Sprite KeySmall;

		// Token: 0x02003693 RID: 13971
		[CompilerGenerated]
		[Serializable]
		public class Class3188
		{
			// Token: 0x060151BC RID: 86460 RVA: 0x0025D53E File Offset: 0x0025B73E
			public bool method_0(InputSource keyVariant)
			{
				return keyVariant == null || keyVariant.IsEmpty;
			}

			// Token: 0x060151BD RID: 86461 RVA: 0x0025D54B File Offset: 0x0025B74B
			public bool method_1(InputSource keyVariant)
			{
				return !keyVariant.IsEmpty;
			}

			// Token: 0x060151BE RID: 86462 RVA: 0x0025D556 File Offset: 0x0025B756
			public bool method_2(InputSource keyVariant)
			{
				return !keyVariant.IsEmpty;
			}

			// Token: 0x04011DD4 RID: 73172
			public static readonly KeyBannerGenerator.Class3188 class3188_0 = new KeyBannerGenerator.Class3188();

			// Token: 0x04011DD5 RID: 73173
			public static Func<InputSource, bool> func_0;

			// Token: 0x04011DD6 RID: 73174
			public static Func<InputSource, bool> func_1;

			// Token: 0x04011DD7 RID: 73175
			public static Func<InputSource, bool> func_2;
		}

		// Token: 0x02003694 RID: 13972
		[CompilerGenerated]
		public class Class3189
		{
			// Token: 0x060151C0 RID: 86464 RVA: 0x0025D569 File Offset: 0x0025B769
			public bool method_0(AxisGroup e)
			{
				return e.axisName == this.keyCombination.Axis.AxisPairName;
			}

			// Token: 0x04011DD8 RID: 73176
			public KeyCombination keyCombination;
		}

		// Token: 0x02003695 RID: 13973
		[CompilerGenerated]
		public class Class3190
		{
			// Token: 0x060151C2 RID: 86466 RVA: 0x0025D58B File Offset: 0x0025B78B
			public bool method_0(KeyGroup e)
			{
				return e.keyName == this.key;
			}

			// Token: 0x04011DD9 RID: 73177
			public EGameKey key;
		}

		// Token: 0x02003696 RID: 13974
		[CompilerGenerated]
		public class Class3191
		{
			// Token: 0x060151C4 RID: 86468 RVA: 0x0025D5A3 File Offset: 0x0025B7A3
			public bool method_0(KeyGroup e)
			{
				return e.keyName == this.secondKey;
			}

			// Token: 0x04011DDA RID: 73178
			public EGameKey secondKey;
		}
	}
}
