using System;
using System.Threading.Tasks;

namespace Bsg.GameSettings
{
	// Token: 0x02000A27 RID: 2599
	[Serializable]
	public class EquatableGameSetting<T> : StateGameSetting<T> where T : IEquatable<T>
	{
		// Token: 0x06005459 RID: 21593 RVA: 0x001B0661 File Offset: 0x001AE861
		public EquatableGameSetting(string key, T defaultValue, Func<T, Task<T>> asyncPreProcessor) : base(key, defaultValue, asyncPreProcessor)
		{
		}

		// Token: 0x0600545A RID: 21594 RVA: 0x001B066C File Offset: 0x001AE86C
		public EquatableGameSetting(string key, T defaultValue, Func<T, T> preProcessor) : base(key, defaultValue, preProcessor)
		{
		}

		// Token: 0x0600545B RID: 21595 RVA: 0x003DA9A0 File Offset: 0x003D8BA0
		public override bool HasSameValue(GameSetting<T> other)
		{
			if (GameSetting<T>.IsNullable)
			{
				bool flag = base.Value == null;
				bool flag2 = other.Value == null;
				if (flag || flag2)
				{
					return flag == flag2;
				}
			}
			T value = other.Value;
			return value.Equals(base.Value);
		}
	}
}
