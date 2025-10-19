using System;
using Diz.LanguageExtensions;

// Token: 0x02000E7F RID: 3711
public interface IInventoryEventResult
{
	// Token: 0x17000FF7 RID: 4087
	// (get) Token: 0x060072A2 RID: 29346
	Error Error { get; }

	// Token: 0x17000FF8 RID: 4088
	// (get) Token: 0x060072A3 RID: 29347
	bool Succeeded { get; }

	// Token: 0x17000FF9 RID: 4089
	// (get) Token: 0x060072A4 RID: 29348
	bool Failed { get; }
}
