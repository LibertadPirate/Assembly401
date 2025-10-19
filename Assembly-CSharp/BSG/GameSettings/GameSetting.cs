using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Diz.Binding;

namespace Bsg.GameSettings
{
	// Token: 0x02000A25 RID: 2597
	[Serializable]
	public abstract class GameSetting<T> : IGameSetting, IBindable<T>
	{
		// Token: 0x17000C3D RID: 3133
		// (get) Token: 0x06005434 RID: 21556 RVA: 0x001B04F4 File Offset: 0x001AE6F4
		public string Key { get; }

		// Token: 0x17000C3E RID: 3134
		// (get) Token: 0x06005435 RID: 21557 RVA: 0x001B04FC File Offset: 0x001AE6FC
		// (set) Token: 0x06005436 RID: 21558 RVA: 0x001B0504 File Offset: 0x001AE704
		public bool IsAvailableToEdit { get; set; }

		// Token: 0x17000C3F RID: 3135
		// (get) Token: 0x06005437 RID: 21559 RVA: 0x001B050D File Offset: 0x001AE70D
		// (set) Token: 0x06005438 RID: 21560 RVA: 0x001B0515 File Offset: 0x001AE715
		public T Value
		{
			get
			{
				return this.GetValue();
			}
			set
			{
				this.SetValue(value).HandleExceptions();
			}
		}

		// Token: 0x17000C40 RID: 3136
		// (get) Token: 0x06005439 RID: 21561 RVA: 0x001B0523 File Offset: 0x001AE723
		// (set) Token: 0x0600543A RID: 21562 RVA: 0x001B0530 File Offset: 0x001AE730
		public object ObjectValue
		{
			get
			{
				return this.Value;
			}
			set
			{
				this.Value = (T)((object)value);
			}
		}

		// Token: 0x17000C41 RID: 3137
		// (get) Token: 0x0600543B RID: 21563 RVA: 0x001B053E File Offset: 0x001AE73E
		public Type ObjectType
		{
			get
			{
				return GameSetting<T>.SettingType;
			}
		}

		// Token: 0x0600543C RID: 21564
		public abstract T GetValue();

		// Token: 0x0600543D RID: 21565
		public abstract Task SetValue(T value);

		// Token: 0x0600543E RID: 21566 RVA: 0x003DA768 File Offset: 0x003D8968
		public bool HasSameValue_1(IGameSetting other)
		{
			GameSetting<T> gameSetting = other as GameSetting<T>;
			if (gameSetting == null)
			{
				throw new InvalidOperationException("Other IGameSetting should be type GameSetting with " + GameSetting<T>.SettingType.FullName);
			}
			return this.HasSameValue(gameSetting);
		}

		// Token: 0x0600543F RID: 21567 RVA: 0x003DA7A0 File Offset: 0x003D89A0
		public void TakeValueFrom_1(IGameSetting other)
		{
			GameSetting<T> gameSetting = other as GameSetting<T>;
			if (gameSetting == null)
			{
				throw new InvalidOperationException("Other IGameSetting should be type GameSetting with " + GameSetting<T>.SettingType.FullName);
			}
			this.TakeValueFrom(gameSetting);
		}

		// Token: 0x06005440 RID: 21568 RVA: 0x003DA7D8 File Offset: 0x003D89D8
		public GameSetting(string key, Func<T, T> preProcessor)
		{
			GameSetting<T>.Class770 @class = new GameSetting<T>.Class770();
			@class.preProcessor = preProcessor;
			base..ctor();
			this.Key = key;
			this.IsAvailableToEdit = true;
			if (@class.preProcessor != null)
			{
				this.AsyncPreProcessor = new Func<T, Task<T>>(@class.method_0);
			}
		}

		// Token: 0x06005441 RID: 21569 RVA: 0x001B0545 File Offset: 0x001AE745
		public GameSetting(string key, Func<T, Task<T>> asyncPreProcessor)
		{
			this.Key = key;
			this.IsAvailableToEdit = true;
			this.AsyncPreProcessor = asyncPreProcessor;
		}

		// Token: 0x06005442 RID: 21570 RVA: 0x001B0562 File Offset: 0x001AE762
		public Task<T> PreProcessValue(T value)
		{
			if (!this.IsAvailableToEdit)
			{
				throw new Exception("Setting " + this.Key + " is not available to edit");
			}
			if (this.AsyncPreProcessor == null)
			{
				return Task.FromResult<T>(value);
			}
			return this.AsyncPreProcessor(value);
		}

		// Token: 0x06005443 RID: 21571
		public abstract bool HasSameValue(GameSetting<T> other);

		// Token: 0x06005444 RID: 21572
		public abstract void TakeValueFrom(GameSetting<T> other);

		// Token: 0x06005445 RID: 21573
		public abstract Action Bind(Action<T> handler);

		// Token: 0x06005446 RID: 21574
		public abstract Action Subscribe(Action<T> handler);

		// Token: 0x06005447 RID: 21575
		public abstract Action BindWithoutValue(IHandler handler);

		// Token: 0x06005448 RID: 21576
		public abstract void ResetToDefault();

		// Token: 0x06005449 RID: 21577
		public abstract void ForceApply();

		// Token: 0x0600544A RID: 21578 RVA: 0x003DA820 File Offset: 0x003D8A20
		public override string ToString()
		{
			string[] array = new string[6];
			array[0] = "GameSetting ";
			array[1] = this.Key;
			array[2] = " with ";
			array[3] = GameSetting<T>.SettingType.Name;
			array[4] = ":";
			int num = 5;
			T value = this.Value;
			array[num] = value.ToString();
			return string.Concat(array);
		}

		// Token: 0x0600544B RID: 21579 RVA: 0x001B05A2 File Offset: 0x001AE7A2
		public static implicit operator T(GameSetting<T> setting)
		{
			return setting.Value;
		}

		// Token: 0x04004A9B RID: 19099
		[NonSerialized]
		public static Type SettingType = typeof(T);

		// Token: 0x04004A9C RID: 19100
		[NonSerialized]
		public static bool IsNullable = default(T) == null;

		// Token: 0x04004A9F RID: 19103
		[NonSerialized]
		public Func<T, Task<T>> AsyncPreProcessor;

		// Token: 0x0200266F RID: 9839
		[CompilerGenerated]
		public class Class770
		{
			// Token: 0x060119A0 RID: 72096 RVA: 0x002372FA File Offset: 0x002354FA
			public Task<T> method_0(T value)
			{
				return Task.FromResult<T>(this.preProcessor(value));
			}

			// Token: 0x0400E0B0 RID: 57520
			public Func<T, T> preProcessor;
		}
	}
}
