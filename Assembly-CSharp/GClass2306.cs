using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT;
using EFT.UI;

// Token: 0x0200122B RID: 4651
public class GClass2306 : GClass2305
{
	// Token: 0x0600925D RID: 37469 RVA: 0x004B4434 File Offset: 0x004B2634
	public static Task<GClass2306> Execute(ISession session)
	{
		GClass2306.Struct427 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GClass2306>.Create();
		@struct.session = session;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2306.Struct427>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600925E RID: 37470 RVA: 0x001D9F45 File Offset: 0x001D8145
	public override GInterface477 GetWelcomeScreenController(IBackEndSession session)
	{
		return new EftWelcomeScreen.GClass3907(session);
	}

	// Token: 0x0600925F RID: 37471 RVA: 0x001D9F4D File Offset: 0x001D814D
	public override GInterface476 GetSetNicknameScreenController(string reservedNickname)
	{
		return new EftSetNicknameScreen.GClass3906(reservedNickname);
	}

	// Token: 0x06009260 RID: 37472 RVA: 0x001D9F55 File Offset: 0x001D8155
	public override GInterface475 GetSideSelectionScreenController(Profile bearProfile, Profile usecProfile, GClass2305.GClass2307 profileData, ESessionMode sessionMode, bool showAsRoot, string reservedNickname)
	{
		return new EftAccountSideSelectionScreen.GClass3905(bearProfile, usecProfile, profileData, sessionMode, showAsRoot, reservedNickname);
	}
}
