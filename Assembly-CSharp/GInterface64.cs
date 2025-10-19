using System;
using System.Threading.Tasks;
using JetBrains.Annotations;

// Token: 0x02000A2E RID: 2606
public interface GInterface64
{
	// Token: 0x06005482 RID: 21634
	Task<T> Load<T>([NotNull] T settingsGroup) where T : GClass1081<T>;

	// Token: 0x06005483 RID: 21635
	Task Save<T>([NotNull] T settingsGroup) where T : GClass1081<T>;
}
