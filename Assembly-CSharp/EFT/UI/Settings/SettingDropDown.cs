using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Bsg.GameSettings;
using UnityEngine;

namespace EFT.UI.Settings
{
	// Token: 0x02001F9C RID: 8092
	public class SettingDropDown : SettingControl
	{
		// Token: 0x170029C4 RID: 10692
		// (get) Token: 0x0600F985 RID: 63877 RVA: 0x0022071A File Offset: 0x0021E91A
		public UiElementBlocker Blocker
		{
			get
			{
				return this._blocker;
			}
		}

		// Token: 0x170029C5 RID: 10693
		// (get) Token: 0x0600F986 RID: 63878 RVA: 0x00220722 File Offset: 0x0021E922
		public override Component TargetComponent
		{
			get
			{
				return this.DropDown;
			}
		}

		// Token: 0x0600F987 RID: 63879 RVA: 0x0022072A File Offset: 0x0021E92A
		public override void Close()
		{
			base.Close();
			this.DropDown.Close();
		}

		// Token: 0x0600F988 RID: 63880 RVA: 0x005F3CE4 File Offset: 0x005F1EE4
		public void BindToEnum<T>(GameSetting<T> setting, bool twoWays = false, Func<int, bool> validator = null, Action customUpdater = null) where T : struct, Enum
		{
			SettingDropDown.Class3203<T> @class = new SettingDropDown.Class3203<T>();
			@class.setting = setting;
			@class.customUpdater = customUpdater;
			base.InitSetting(@class.setting);
			this.DropDown.Show(new Func<IEnumerable<string>>(GClass866<T>.GetLocalizedNames), validator);
			this.DropDown.UpdateValue(GClass866<T>.IndexOf(@class.setting), false, null, null);
			this.UI.SubscribeEvent<int>(this.DropDown.OnValueChanged, new Action<int>(@class.method_0));
			if (twoWays)
			{
				this.UI.AddDisposable(@class.setting.Subscribe(new Action<T>(this.method_0<T>)));
			}
		}

		// Token: 0x0600F989 RID: 63881 RVA: 0x0022073D File Offset: 0x0021E93D
		public void BindTo<T>(GameSetting<T> setting, ReadOnlyCollection<T> variants, Func<T, string> stringConverter)
		{
			base.InitSetting(setting);
			this.UI.AddDisposable(SettingDropDown.BindDropDownToSetting<T>(this.DropDown, setting, variants, stringConverter));
		}

		// Token: 0x0600F98A RID: 63882 RVA: 0x005F3DA0 File Offset: 0x005F1FA0
		public static Action BindDropDownToSetting<T>(DropDownBox dropdown, GameSetting<T> setting, ReadOnlyCollection<T> variants, Func<T, string> stringConverter)
		{
			SettingDropDown.Class3204<T> @class = new SettingDropDown.Class3204<T>();
			@class.setting = setting;
			@class.dropdown = dropdown;
			@class.variants = variants;
			@class.stringConverter = stringConverter;
			@class.dropdown.Show(@class.variants.Select(@class.stringConverter), null);
			Action result = @class.dropdown.OnValueChanged.Subscribe(new Action<int>(@class.method_2));
			@class.method_1();
			return result;
		}

		// Token: 0x0600F98B RID: 63883 RVA: 0x0022075F File Offset: 0x0021E95F
		public void method_0<T>(T value) where T : struct, Enum
		{
			SettingDropDown.smethod_0<T>(this.DropDown, value, GClass866<T>.Values);
		}

		// Token: 0x0600F98C RID: 63884 RVA: 0x005F3E10 File Offset: 0x005F2010
		public static bool smethod_0<T>(DropDownBox dropdown, T value, ReadOnlyCollection<T> variants)
		{
			int num = Mathf.Clamp(variants.IndexOf(value), 0, variants.Count);
			dropdown.UpdateValue(num, false, null, null);
			return num >= 0;
		}

		// Token: 0x0600F98D RID: 63885 RVA: 0x005F3E54 File Offset: 0x005F2054
		public static CompositeDisposableClass BindTwoWaySettingDropDown<T>(DropDownBox dropdown, GameSetting<T> setting, ReadOnlyCollection<T> variants, Func<T, string> stringConverter)
		{
			SettingDropDown.Class3202<T> @class = new SettingDropDown.Class3202<T>();
			@class.dropdown = dropdown;
			@class.variants = variants;
			CompositeDisposableClass compositeDisposableClass = new CompositeDisposableClass();
			compositeDisposableClass.AddDisposable(SettingDropDown.BindDropDownToSetting<T>(@class.dropdown, setting, @class.variants, stringConverter));
			compositeDisposableClass.SubscribeState<T>(setting, new Action<T>(@class.method_0));
			compositeDisposableClass.AddDisposable<DropDownBox>(@class.dropdown);
			return compositeDisposableClass;
		}

		// Token: 0x0400BF23 RID: 48931
		[SerializeField]
		private DropDownBox DropDown;

		// Token: 0x0400BF24 RID: 48932
		[SerializeField]
		private UiElementBlocker _blocker;

		// Token: 0x020036A1 RID: 13985
		[CompilerGenerated]
		public class Class3202<T>
		{
			// Token: 0x060151E6 RID: 86502 RVA: 0x0025D71C File Offset: 0x0025B91C
			public void method_0(T x)
			{
				SettingDropDown.smethod_0<T>(this.dropdown, x, this.variants);
			}

			// Token: 0x04011DF9 RID: 73209
			public DropDownBox dropdown;

			// Token: 0x04011DFA RID: 73210
			public ReadOnlyCollection<T> variants;
		}

		// Token: 0x020036A2 RID: 13986
		[CompilerGenerated]
		public class Class3203<T> where T : struct, Enum
		{
			// Token: 0x060151E8 RID: 86504 RVA: 0x0025D739 File Offset: 0x0025B939
			public void method_0(int index)
			{
				this.setting.Value = GClass866<T>.Values[index];
				Action action = this.customUpdater;
				if (action == null)
				{
					return;
				}
				action();
			}

			// Token: 0x04011DFB RID: 73211
			public GameSetting<T> setting;

			// Token: 0x04011DFC RID: 73212
			public Action customUpdater;
		}

		// Token: 0x020036A3 RID: 13987
		[CompilerGenerated]
		public class Class3204<T>
		{
			// Token: 0x060151EA RID: 86506 RVA: 0x0070C314 File Offset: 0x0070A514
			public Task method_0(T value)
			{
				SettingDropDown.Class3204<T>.Struct1177 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
				@struct.class3204_0 = this;
				@struct.value = value;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<SettingDropDown.Class3204<T>.Struct1177>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x060151EB RID: 86507 RVA: 0x0070C360 File Offset: 0x0070A560
			public void method_1()
			{
				if (SettingDropDown.smethod_0<T>(this.dropdown, this.setting, this.variants))
				{
					this.dropdown.SetLabelText(this.stringConverter(this.setting));
				}
			}

			// Token: 0x060151EC RID: 86508 RVA: 0x0025D769 File Offset: 0x0025B969
			public void method_2(int index)
			{
				this.method_0(this.variants[index]).HandleExceptions();
			}

			// Token: 0x04011DFD RID: 73213
			public GameSetting<T> setting;

			// Token: 0x04011DFE RID: 73214
			public DropDownBox dropdown;

			// Token: 0x04011DFF RID: 73215
			public ReadOnlyCollection<T> variants;

			// Token: 0x04011E00 RID: 73216
			public Func<T, string> stringConverter;

			// Token: 0x02003ADF RID: 15071
			[StructLayout(LayoutKind.Auto)]
			public struct Struct1177 : IAsyncStateMachine
			{
				// Token: 0x06016205 RID: 90629 RVA: 0x0073C290 File Offset: 0x0073A490
				public void MoveNext()
				{
					int num = this.int_0;
					SettingDropDown.Class3204<T> @class = this.class3204_0;
					try
					{
						TaskAwaiter taskAwaiter_;
						if (num != 0)
						{
							taskAwaiter_ = @class.setting.SetValue(this.value).GetAwaiter();
							if (!taskAwaiter_.IsCompleted)
							{
								this.int_0 = 0;
								this.TaskAwaiter_0 = taskAwaiter_;
								this.asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted<TaskAwaiter, SettingDropDown.Class3204<T>.Struct1177>(ref taskAwaiter_, ref this);
								return;
							}
						}
						else
						{
							taskAwaiter_ = this.TaskAwaiter_0;
							this.TaskAwaiter_0 = default(TaskAwaiter);
							this.int_0 = -1;
						}
						taskAwaiter_.GetResult();
						@class.method_1();
					}
					catch (Exception exception)
					{
						this.int_0 = -2;
						this.asyncTaskMethodBuilder_0.SetException(exception);
						return;
					}
					this.int_0 = -2;
					this.asyncTaskMethodBuilder_0.SetResult();
				}

				// Token: 0x06016206 RID: 90630 RVA: 0x00269DEC File Offset: 0x00267FEC
				[DebuggerHidden]
				public void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					this.asyncTaskMethodBuilder_0.SetStateMachine(stateMachine);
				}

				// Token: 0x04012CBC RID: 76988
				public int int_0;

				// Token: 0x04012CBD RID: 76989
				public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

				// Token: 0x04012CBE RID: 76990
				public SettingDropDown.Class3204<T> class3204_0;

				// Token: 0x04012CBF RID: 76991
				public T value;

				// Token: 0x04012CC0 RID: 76992
				[NonSerialized]
				public TaskAwaiter TaskAwaiter_0;
			}
		}
	}
}
