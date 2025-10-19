using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Bsg.GameSettings;
using EFT.InputSystem;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Settings
{
	// Token: 0x02001FA7 RID: 8103
	public abstract class SettingsTab : UIInputNode
	{
		// Token: 0x14000415 RID: 1045
		// (add) Token: 0x0600F9FA RID: 63994 RVA: 0x005F7200 File Offset: 0x005F5400
		// (remove) Token: 0x0600F9FB RID: 63995 RVA: 0x005F7238 File Offset: 0x005F5438
		public event Action<bool> OnLoadingInProgress
		{
			[CompilerGenerated]
			add
			{
				Action<bool> action = this.action_0;
				Action<bool> action2;
				do
				{
					action2 = action;
					Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<bool> action = this.action_0;
				Action<bool> action2;
				do
				{
					action2 = action;
					Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x170029CA RID: 10698
		// (set) Token: 0x0600F9FC RID: 63996 RVA: 0x00220AE5 File Offset: 0x0021ECE5
		public bool IsSelected
		{
			set
			{
				base.gameObject.SetActive(value);
				if (value)
				{
					this.OnTabSelected();
				}
			}
		}

		// Token: 0x0600F9FD RID: 63997
		public abstract Task TakeSettingsFrom(SharedGameSettingsClass settingsManager);

		// Token: 0x0600F9FE RID: 63998 RVA: 0x00220AFC File Offset: 0x0021ECFC
		public virtual void OnTabSelected()
		{
		}

		// Token: 0x0600F9FF RID: 63999 RVA: 0x005F7270 File Offset: 0x005F5470
		public override void Close()
		{
			if (this.list_1 != null)
			{
				foreach (SettingControl settingControl in this.list_1)
				{
					settingControl.Close();
					UnityEngine.Object.Destroy(settingControl.gameObject);
				}
				this.list_1.Clear();
			}
			base.Close();
		}

		// Token: 0x0600FA00 RID: 64000 RVA: 0x005F72E8 File Offset: 0x005F54E8
		public T CreateControl<T>(T prefab, Transform parent) where T : SettingControl
		{
			SettingsTab.Class3231<T> @class = new SettingsTab.Class3231<T>();
			@class.settingsTab_0 = this;
			@class.instance = UnityEngine.Object.Instantiate<T>(prefab, parent);
			this.list_1 = (this.list_1 ?? new List<SettingControl>(8));
			this.list_1.Add(@class.instance);
			@class.instance.gameObject.SetActive(true);
			this._children.Add(@class.instance);
			this.UI.AddDisposable(new Action(@class.method_0));
			return @class.instance;
		}

		// Token: 0x0600FA01 RID: 64001 RVA: 0x00220AFE File Offset: 0x0021ECFE
		public void SetLoadingStatus(bool inProgress)
		{
			Action<bool> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(inProgress);
		}

		// Token: 0x0600FA02 RID: 64002 RVA: 0x00220B11 File Offset: 0x0021ED11
		public void RegisterDropDown(DropDownBox dropDownBox)
		{
			this.UI.AddDisposable<DropDownBox>(dropDownBox);
		}

		// Token: 0x0600FA03 RID: 64003 RVA: 0x005F7384 File Offset: 0x005F5584
		[Obsolete("Replace this with SettingDropDown")]
		public void ShowEnumDropDown<T>(DropDownBox dropdown, GameSetting<T> setting, string localizationPrefix = null, Action valueChanged = null) where T : struct, Enum
		{
			SettingsTab.Class3232<T> @class = new SettingsTab.Class3232<T>();
			@class.localizationPrefix = localizationPrefix;
			@class.setting = setting;
			@class.valueChanged = valueChanged;
			dropdown.Show(new Func<IEnumerable<string>>(@class.method_0), null);
			dropdown.UpdateValue(GClass866<T>.IndexOf(@class.setting), false, null, null);
			this.UI.SubscribeEvent<int>(dropdown.OnValueChanged, new Action<int>(@class.method_2));
			this.RegisterDropDown(dropdown);
		}

		// Token: 0x0600FA04 RID: 64004 RVA: 0x005F7410 File Offset: 0x005F5610
		[Obsolete("Replace this with SettingSelectSlider")]
		public void BindSelectSliderToSetting<T>(SelectSlider slider, GameSetting<T> setting, ReadOnlyCollection<T> variants, Func<T, string> stringConverter, Action valueChanged = null)
		{
			SettingsTab.Class3233<T> @class = new SettingsTab.Class3233<T>();
			@class.setting = setting;
			@class.variants = variants;
			@class.valueChanged = valueChanged;
			slider.Show(@class.variants.Select(stringConverter).ToArray<string>());
			this.UI.AddDisposable<SelectSlider>(slider);
			slider.Bind(new Action<int>(@class.method_0));
			if (SettingSelectSlider.UpdateSliderValue<T>(slider, @class.setting, @class.variants))
			{
				slider.method_1(stringConverter(@class.setting));
			}
		}

		// Token: 0x0600FA05 RID: 64005 RVA: 0x005F74A4 File Offset: 0x005F56A4
		[Obsolete("Replace this with SettingDropDown")]
		public void ShowEnumDropDownWithAvailability<T>(DropDownBox dropdown, GameSetting<T> setting, List<bool> availability, string localizationPrefix = null, Action valueChanged = null) where T : struct, Enum
		{
			SettingsTab.Class3234<T> @class = new SettingsTab.Class3234<T>();
			@class.localizationPrefix = localizationPrefix;
			@class.availability = availability;
			@class.setting = setting;
			@class.valueChanged = valueChanged;
			ReadOnlyCollection<string> names = GClass866<T>.Names;
			SettingsTab.Class3234<T> class2 = @class;
			IEnumerable<string> values;
			if (!string.IsNullOrEmpty(@class.localizationPrefix))
			{
				IEnumerable<string> enumerable = names.Select(new Func<string, string>(@class.method_0)).ToArray<string>();
				values = enumerable;
			}
			else
			{
				values = names.Select(new Func<string, string>(SettingsTab.Class3230<T>.class3230_0.method_0));
			}
			class2.values = values;
			dropdown.Show(new Func<IEnumerable<string>>(@class.method_1), new Func<int, bool>(@class.method_2));
			dropdown.UpdateValue(GClass866<T>.IndexOf(@class.setting), false, null, null);
			this.UI.SubscribeEvent<int>(dropdown.OnValueChanged, new Action<int>(@class.method_3));
			this.RegisterDropDown(dropdown);
		}

		// Token: 0x0600FA06 RID: 64006 RVA: 0x005F759C File Offset: 0x005F579C
		public void ShowFakeSlider(SelectSlider selectSlider)
		{
			selectSlider.Show(SettingsTab.string_0);
			selectSlider.UpdateValue(SettingsTab.string_0.Length - 1, false, null, null);
			this.UI.AddDisposable<SelectSlider>(selectSlider);
		}

		// Token: 0x0600FA07 RID: 64007 RVA: 0x005F75E4 File Offset: 0x005F57E4
		[Obsolete("Replace this with SettingFloatSlider")]
		public static void BindNumberSliderToSetting(NumberSlider slider, GameSetting<int> setting, float minValue, float maxValue)
		{
			SettingsTab.Class3235 @class = new SettingsTab.Class3235();
			@class.setting = setting;
			slider.Show(minValue, maxValue, "0");
			slider.UpdateValue((float)@class.setting, true, new float?(minValue), new float?(maxValue));
			slider.Bind(new Action<float>(@class.method_0));
		}

		// Token: 0x0600FA08 RID: 64008 RVA: 0x005F763C File Offset: 0x005F583C
		[Obsolete("Replace this with SettingFloatSlider")]
		public static void BindNumberSliderToSetting(NumberSlider slider, GameSetting<float> setting, float minValue, float maxValue, string format)
		{
			SettingsTab.Class3236 @class = new SettingsTab.Class3236();
			@class.setting = setting;
			slider.Show(minValue, maxValue, format);
			slider.UpdateValue(@class.setting, true, new float?(minValue), new float?(maxValue));
			slider.Bind(new Action<float>(@class.method_0));
		}

		// Token: 0x0600FA09 RID: 64009 RVA: 0x005F7690 File Offset: 0x005F5890
		[Obsolete("Replace this with SettingToggle")]
		public static void BindToggleToSetting(UpdatableToggle toggle, GameSetting<bool> setting, Action valueChanged = null)
		{
			SettingsTab.Class3237 @class = new SettingsTab.Class3237();
			@class.setting = setting;
			@class.valueChanged = valueChanged;
			toggle.UpdateValue(@class.setting, false, null, null);
			toggle.Bind(new Action<bool>(@class.method_0));
		}

		// Token: 0x0600FA0A RID: 64010 RVA: 0x005F76E8 File Offset: 0x005F58E8
		public static void ShowFakeToggle(UpdatableToggle toggle)
		{
			toggle.UpdateValue(false, false, null, null);
		}

		// Token: 0x0600FA0B RID: 64011 RVA: 0x00220B20 File Offset: 0x0021ED20
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			return InputNode.ETranslateResult.Ignore;
		}

		// Token: 0x0600FA0C RID: 64012 RVA: 0x00220B23 File Offset: 0x0021ED23
		public override void TranslateAxes(ref float[] axes)
		{
		}

		// Token: 0x0600FA0D RID: 64013 RVA: 0x00220B25 File Offset: 0x0021ED25
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.Ignore;
		}

		// Token: 0x0600FA0E RID: 64014 RVA: 0x00220B28 File Offset: 0x0021ED28
		public SettingsTab()
		{
		}

		// Token: 0x0400BFDF RID: 49119
		[CompilerGenerated]
		private Action<bool> action_0;

		// Token: 0x0400BFE0 RID: 49120
		private static readonly string[] string_0 = new string[]
		{
			"0",
			"10",
			"20",
			"30",
			"40",
			"50",
			"60",
			"70",
			"80",
			"90",
			"100"
		};

		// Token: 0x0400BFE1 RID: 49121
		private List<SettingControl> list_1;

		// Token: 0x020036C2 RID: 14018
		[Obsolete("Replace this with UiElementBlocker")]
		[Serializable]
		public struct ElementBlocker
		{
			// Token: 0x06015277 RID: 86647 RVA: 0x0025DD78 File Offset: 0x0025BF78
			public void StartBlock(string reason = null)
			{
				this.Graphic.enabled = true;
				this.Group.SetUnlockStatus(false, true);
				this.Tooltip.enabled = !string.IsNullOrEmpty(reason);
				this.Tooltip.SetMessageText(reason, false);
			}

			// Token: 0x06015278 RID: 86648 RVA: 0x0025DDB4 File Offset: 0x0025BFB4
			public void RemoveBlock()
			{
				this.Graphic.enabled = false;
				this.Group.SetUnlockStatus(true, true);
				this.Tooltip.enabled = false;
			}

			// Token: 0x04011E6A RID: 73322
			public Graphic Graphic;

			// Token: 0x04011E6B RID: 73323
			public CanvasGroup Group;

			// Token: 0x04011E6C RID: 73324
			public HoverTooltipArea Tooltip;
		}

		// Token: 0x020036C3 RID: 14019
		[CompilerGenerated]
		[Serializable]
		public class Class3230<T> where T : struct, Enum
		{
			// Token: 0x0601527B RID: 86651 RVA: 0x0025DDEF File Offset: 0x0025BFEF
			public string method_0(string x)
			{
				return x.Localized(null);
			}

			// Token: 0x04011E6D RID: 73325
			public static readonly SettingsTab.Class3230<T> class3230_0 = new SettingsTab.Class3230<T>();

			// Token: 0x04011E6E RID: 73326
			public static Func<string, string> func_0;
		}

		// Token: 0x020036C4 RID: 14020
		[CompilerGenerated]
		public class Class3231<T> where T : SettingControl
		{
			// Token: 0x0601527D RID: 86653 RVA: 0x0025DE00 File Offset: 0x0025C000
			public void method_0()
			{
				this.settingsTab_0._children.Remove(this.instance);
			}

			// Token: 0x04011E6F RID: 73327
			public SettingsTab settingsTab_0;

			// Token: 0x04011E70 RID: 73328
			public T instance;
		}

		// Token: 0x020036C5 RID: 14021
		[CompilerGenerated]
		public class Class3232<T> where T : struct, Enum
		{
			// Token: 0x0601527F RID: 86655 RVA: 0x0070D11C File Offset: 0x0070B31C
			public IEnumerable<string> method_0()
			{
				if (!string.IsNullOrEmpty(this.localizationPrefix))
				{
					IEnumerable<string> names = GClass866<T>.Names;
					Func<string, string> selector;
					if ((selector = this.func_0) == null)
					{
						selector = (this.func_0 = new Func<string, string>(this.method_1));
					}
					return names.Select(selector).ToArray<string>();
				}
				return GClass866<T>.Names.Localized(EStringCase.None);
			}

			// Token: 0x06015280 RID: 86656 RVA: 0x0025DE26 File Offset: 0x0025C026
			public string method_1(string x)
			{
				return (this.localizationPrefix + x).Localized(null);
			}

			// Token: 0x06015281 RID: 86657 RVA: 0x0025DE3A File Offset: 0x0025C03A
			public void method_2(int index)
			{
				this.setting.Value = GClass866<T>.Values[index];
				Action action = this.valueChanged;
				if (action == null)
				{
					return;
				}
				action();
			}

			// Token: 0x04011E71 RID: 73329
			public string localizationPrefix;

			// Token: 0x04011E72 RID: 73330
			public GameSetting<T> setting;

			// Token: 0x04011E73 RID: 73331
			public Action valueChanged;

			// Token: 0x04011E74 RID: 73332
			public Func<string, string> func_0;
		}

		// Token: 0x020036C6 RID: 14022
		[CompilerGenerated]
		public class Class3233<T>
		{
			// Token: 0x06015283 RID: 86659 RVA: 0x0025DE6A File Offset: 0x0025C06A
			public void method_0(int index)
			{
				this.setting.Value = this.variants[index];
				Action action = this.valueChanged;
				if (action == null)
				{
					return;
				}
				action();
			}

			// Token: 0x04011E75 RID: 73333
			public GameSetting<T> setting;

			// Token: 0x04011E76 RID: 73334
			public ReadOnlyCollection<T> variants;

			// Token: 0x04011E77 RID: 73335
			public Action valueChanged;
		}

		// Token: 0x020036C7 RID: 14023
		[CompilerGenerated]
		public class Class3234<T> where T : struct, Enum
		{
			// Token: 0x06015285 RID: 86661 RVA: 0x0025DE9B File Offset: 0x0025C09B
			public string method_0(string x)
			{
				return (this.localizationPrefix + x).Localized(null);
			}

			// Token: 0x06015286 RID: 86662 RVA: 0x0025DEAF File Offset: 0x0025C0AF
			public IEnumerable<string> method_1()
			{
				return this.values;
			}

			// Token: 0x06015287 RID: 86663 RVA: 0x0025DEB7 File Offset: 0x0025C0B7
			public bool method_2(int i)
			{
				return this.availability[i];
			}

			// Token: 0x06015288 RID: 86664 RVA: 0x0025DEC5 File Offset: 0x0025C0C5
			public void method_3(int index)
			{
				this.setting.Value = GClass866<T>.Values[index];
				Action action = this.valueChanged;
				if (action == null)
				{
					return;
				}
				action();
			}

			// Token: 0x04011E78 RID: 73336
			public string localizationPrefix;

			// Token: 0x04011E79 RID: 73337
			public IEnumerable<string> values;

			// Token: 0x04011E7A RID: 73338
			public List<bool> availability;

			// Token: 0x04011E7B RID: 73339
			public GameSetting<T> setting;

			// Token: 0x04011E7C RID: 73340
			public Action valueChanged;
		}

		// Token: 0x020036C8 RID: 14024
		[CompilerGenerated]
		public class Class3235
		{
			// Token: 0x0601528A RID: 86666 RVA: 0x0025DEF5 File Offset: 0x0025C0F5
			public void method_0(float value)
			{
				this.setting.Value = (int)value;
			}

			// Token: 0x04011E7D RID: 73341
			public GameSetting<int> setting;
		}

		// Token: 0x020036C9 RID: 14025
		[CompilerGenerated]
		public class Class3236
		{
			// Token: 0x0601528C RID: 86668 RVA: 0x0025DF0C File Offset: 0x0025C10C
			public void method_0(float value)
			{
				this.setting.Value = value;
			}

			// Token: 0x04011E7E RID: 73342
			public GameSetting<float> setting;
		}

		// Token: 0x020036CA RID: 14026
		[CompilerGenerated]
		public class Class3237
		{
			// Token: 0x0601528E RID: 86670 RVA: 0x0025DF22 File Offset: 0x0025C122
			public void method_0(bool arg)
			{
				this.setting.Value = arg;
				Action action = this.valueChanged;
				if (action == null)
				{
					return;
				}
				action();
			}

			// Token: 0x04011E7F RID: 73343
			public GameSetting<bool> setting;

			// Token: 0x04011E80 RID: 73344
			public Action valueChanged;
		}
	}
}
