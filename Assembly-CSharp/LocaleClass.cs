using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using JetBrains.Annotations;

// Token: 0x0200122A RID: 4650
public abstract class LocaleClass
{
	// Token: 0x1700161E RID: 5662
	// (get) Token: 0x06009257 RID: 37463 RVA: 0x001D9F08 File Offset: 0x001D8108
	public static LoggerClass LoggerClass
	{
		get
		{
			LoggerClass result;
			if ((result = LocaleClass.LoggerClass_1) == null)
			{
				result = (LocaleClass.LoggerClass_1 = new GClass718(LoggerMode.Add));
			}
			return result;
		}
	}

	// Token: 0x06009258 RID: 37464 RVA: 0x001D9F1F File Offset: 0x001D811F
	public static Task ReloadLocale(ISession session)
	{
		return LocaleClass.ReloadBackendLocale(null, session, LocaleManagerClass.LocaleManagerClass.String_0);
	}

	// Token: 0x06009259 RID: 37465 RVA: 0x004B4358 File Offset: 0x004B2558
	public static Task ReloadBackendLocale([CanBeNull] IBackendInterface<ISession> backEnd, [CanBeNull] IBackEndSession session, string locale)
	{
		LocaleClass.Struct424 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.backEnd = backEnd;
		@struct.session = session;
		@struct.locale = locale;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<LocaleClass.Struct424>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600925A RID: 37466 RVA: 0x001D9F32 File Offset: 0x001D8132
	public static Task LoadMainMenuLocale(IBackendInterface<ISession> backEnd)
	{
		return LocaleClass.ReloadBackendLocale(backEnd, null, LocaleManagerClass.LocaleManagerClass.String_0);
	}

	// Token: 0x0600925B RID: 37467 RVA: 0x004B43AC File Offset: 0x004B25AC
	public static Task<GameDateTime> Run(ISession backendSession)
	{
		LocaleClass.Struct425 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GameDateTime>.Create();
		@struct.backendSession = backendSession;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<LocaleClass.Struct425>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600925C RID: 37468 RVA: 0x004B43F0 File Offset: 0x004B25F0
	public static Task SelectProfile(ISession backendSession)
	{
		LocaleClass.Struct426 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.backendSession = backendSession;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<LocaleClass.Struct426>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x04007A27 RID: 31271
	[NonSerialized]
	public static LoggerClass LoggerClass_1;

	// Token: 0x02002AF7 RID: 10999
	[CompilerGenerated]
	public class Class1514
	{
		// Token: 0x06012B7A RID: 76666 RVA: 0x00243A26 File Offset: 0x00241C26
		public void method_0(Result<ProfileStatusClass[]> _)
		{
			this.taskSource.SetResult(true);
		}

		// Token: 0x0400F3F7 RID: 62455
		public TaskCompletionSource<bool> taskSource;
	}
}
