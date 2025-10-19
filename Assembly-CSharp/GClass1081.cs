using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Bsg.GameSettings;
using JetBrains.Annotations;

// Token: 0x02000A30 RID: 2608
public abstract class GClass1081<T> where T : GClass1081<T>
{
	// Token: 0x06005485 RID: 21637 RVA: 0x001B0869 File Offset: 0x001AEA69
	public IList<IGameSetting> GetSettingsList()
	{
		return this.List_0;
	}

	// Token: 0x06005486 RID: 21638 RVA: 0x003DAC10 File Offset: 0x003D8E10
	public bool HasSameSettings([NotNull] T other)
	{
		for (int i = 0; i < this.List_0.Count; i++)
		{
			if (!this.List_0[i].HasSameValue(other.List_0[i]))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x06005487 RID: 21639 RVA: 0x003DAC5C File Offset: 0x003D8E5C
	public void TakeSettingsFrom([NotNull] T other)
	{
		for (int i = 0; i < this.List_0.Count; i++)
		{
			this.List_0[i].TakeValueFrom(other.List_0[i]);
		}
	}

	// Token: 0x06005488 RID: 21640 RVA: 0x003DACA4 File Offset: 0x003D8EA4
	public void ForceApply()
	{
		foreach (IGameSetting gameSetting in this.List_0)
		{
			gameSetting.ForceApply();
		}
	}

	// Token: 0x06005489 RID: 21641 RVA: 0x003DACF8 File Offset: 0x003D8EF8
	public bool TryForceApplyDiff([NotNull] T other)
	{
		bool result = false;
		for (int i = 0; i < this.List_0.Count; i++)
		{
			if (!this.List_0[i].HasSameValue(other.List_0[i]))
			{
				this.List_0[i].ForceApply();
				result = true;
			}
		}
		return result;
	}

	// Token: 0x0600548A RID: 21642
	[NotNull]
	public abstract T Clone();

	// Token: 0x0600548B RID: 21643 RVA: 0x001B0871 File Offset: 0x001AEA71
	public V method_0<U, V>([NotNull] V setting) where V : GameSetting<U>
	{
		this.List_0.Add(setting);
		return setting;
	}

	// Token: 0x0600548C RID: 21644 RVA: 0x001B0885 File Offset: 0x001AEA85
	public GameSetting<U> method_1<U>([NotNull] GameSetting<U> setting)
	{
		return this.method_0<U, GameSetting<U>>(setting);
	}

	// Token: 0x0600548D RID: 21645 RVA: 0x001B088E File Offset: 0x001AEA8E
	public GameSetting<U> method_2<U>(string key, U defaultValue = default(U), Func<U, U> preProcessor = null) where U : IEquatable<U>
	{
		return this.method_1<U>(new EquatableGameSetting<U>(key, defaultValue, preProcessor));
	}

	// Token: 0x0600548E RID: 21646 RVA: 0x001B089E File Offset: 0x001AEA9E
	public GameSetting<U> method_3<U>(string key, U defaultValue, Func<U, Task<U>> preProcessor) where U : IEquatable<U>
	{
		return this.method_1<U>(new EquatableGameSetting<U>(key, defaultValue, preProcessor));
	}

	// Token: 0x0600548F RID: 21647 RVA: 0x003DAD58 File Offset: 0x003D8F58
	public GameSetting<U> method_4<U>(string key, U defaultValue = default(U), Func<U, U> preProcessor = null)
	{
		GClass1081<T>.Class773<U> @class = new GClass1081<T>.Class773<U>();
		@class.preProcessor = preProcessor;
		Func<U, Task<U>> preProcessor2 = (@class.preProcessor != null) ? new Func<U, Task<U>>(@class.method_0) : null;
		return this.method_5<U>(key, defaultValue, preProcessor2);
	}

	// Token: 0x06005490 RID: 21648 RVA: 0x001B08AE File Offset: 0x001AEAAE
	public GameSetting<U> method_5<U>(string key, U defaultValue, Func<U, Task<U>> preProcessor)
	{
		return this.method_1<U>(new StateGameSetting<U>(key, defaultValue, preProcessor));
	}

	// Token: 0x06005491 RID: 21649 RVA: 0x001B08BE File Offset: 0x001AEABE
	public ListGameSetting<U> method_6<U>(string key, ListGameSetting<U>.GDelegate37 copyItem = null, ListGameSetting<U>.GDelegate36 equalityCheck = null, Func<List<U>, List<U>> preProcessor = null)
	{
		return this.method_0<List<U>, ListGameSetting<U>>(new ListGameSetting<U>(key, copyItem, equalityCheck, preProcessor));
	}

	// Token: 0x06005492 RID: 21650 RVA: 0x003DAD94 File Offset: 0x003D8F94
	[Conditional("DEBUG")]
	public void method_7(T other)
	{
		if (other.GetType() != base.GetType())
		{
			throw new ArgumentException("Type mismatch!");
		}
		if (other.List_0.Count != this.List_0.Count)
		{
			throw new ArgumentException("Settings count mismatch!");
		}
		for (int i = 0; i < this.List_0.Count; i++)
		{
			IGameSetting gameSetting = this.List_0[i];
			IGameSetting gameSetting2 = other.List_0[i];
			if (gameSetting.ObjectType != gameSetting2.ObjectType)
			{
				throw new ArgumentException(string.Format("Type of setting(index = {0}) mismatch!", i));
			}
		}
	}

	// Token: 0x06005493 RID: 21651 RVA: 0x001B08D0 File Offset: 0x001AEAD0
	public GClass1081()
	{
	}

	// Token: 0x04004AAD RID: 19117
	[NonSerialized]
	public List<IGameSetting> List_0 = new List<IGameSetting>();

	// Token: 0x02002676 RID: 9846
	[CompilerGenerated]
	public class Class773<U>
	{
		// Token: 0x060119B3 RID: 72115 RVA: 0x00237350 File Offset: 0x00235550
		public Task<U> method_0(U value)
		{
			return Task.FromResult<U>(this.preProcessor(value));
		}

		// Token: 0x0400E0C0 RID: 57536
		public Func<U, U> preProcessor;
	}
}
