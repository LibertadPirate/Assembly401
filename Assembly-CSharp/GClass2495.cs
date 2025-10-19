using System;

// Token: 0x020014C5 RID: 5317
public class GClass2495 : GClass2482
{
	// Token: 0x0600AA42 RID: 43586 RVA: 0x004FDCE0 File Offset: 0x004FBEE0
	public override void ApplySingleChange(ISession session, string _, double? newRating)
	{
		RagFairClass ragFair = session.RagFair;
		float myRating = ragFair.MyRating;
		ragFair.SetMyRating((float)newRating.Value, (double)myRating <= newRating.Value);
	}
}
