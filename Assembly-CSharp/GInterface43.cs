using System;
using System.Threading.Tasks;

// Token: 0x020007C7 RID: 1991
public interface GInterface43
{
	// Token: 0x06004208 RID: 16904
	Task LoadSummer();

	// Token: 0x06004209 RID: 16905
	Task LoadWinter();

	// Token: 0x0600420A RID: 16906
	Task LoadSpring();

	// Token: 0x0600420B RID: 16907
	Task LoadSpringEarly();

	// Token: 0x0600420C RID: 16908
	Task LoadAutumn();

	// Token: 0x0600420D RID: 16909
	Task LoadAutumnLate();

	// Token: 0x0600420E RID: 16910
	void Fix();

	// Token: 0x0600420F RID: 16911
	void Unload();
}
