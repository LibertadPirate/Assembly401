using System;
using Comfort.Common;
using Diz.LanguageExtensions;

// Token: 0x02000E86 RID: 3718
public abstract class GClass1617
{
	// Token: 0x060072CF RID: 29391 RVA: 0x001C50E9 File Offset: 0x001C32E9
	public static GStruct154<TBase> Cast<TSource, TBase>(this GStruct154<TSource> source) where TSource : TBase where TBase : IRaiseEvents
	{
		if (source.Error == null)
		{
			return new GStruct154<TBase>((TBase)((object)source.Value));
		}
		return new GStruct154<TBase>(source.Error);
	}

	// Token: 0x060072D0 RID: 29392 RVA: 0x001C5116 File Offset: 0x001C3316
	public static void Invoke<T>(this Callback callback, GStruct156<T> sourceOption)
	{
		if (sourceOption.Succeeded)
		{
			callback.Succeed();
			return;
		}
		Error error = sourceOption.Error;
		callback.Fail((error != null) ? error.ToString() : null);
	}

	// Token: 0x060072D1 RID: 29393 RVA: 0x00450778 File Offset: 0x0044E978
	public static IResult ToResult(this IInventoryEventResult sourceOption)
	{
		if (!sourceOption.Succeeded)
		{
			Error error = sourceOption.Error;
			return new FailedResult((error != null) ? error.ToString() : null, 0);
		}
		return SuccessfulResult.New;
	}
}
