using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InputSystem;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001F01 RID: 7937
	public class CaptchaHandler : UIInputNode, GInterface220
	{
		// Token: 0x0600F403 RID: 62467 RVA: 0x005E2F34 File Offset: 0x005E1134
		public void Init(ISession session)
		{
			this.iSession = session;
			this.profile_0 = session.Profile;
			if (this.traderControllerClass == null)
			{
				StashItemClass rootItem = Singleton<ItemFactoryClass>.Instance.CreateFakeStash(null);
				this.traderControllerClass = new TraderControllerClass(rootItem, "FakeId", "FakeController", true, EOwnerType.Profile);
			}
			this.bool_0 = true;
		}

		// Token: 0x0600F404 RID: 62468 RVA: 0x0021C338 File Offset: 0x0021A538
		public void Activate()
		{
			if (this.bool_1)
			{
				return;
			}
			this.iSession.RegisterCaptchaHandler(this);
			this.bool_1 = true;
		}

		// Token: 0x0600F405 RID: 62469 RVA: 0x0021C356 File Offset: 0x0021A556
		public void Deactivate()
		{
			this.iSession.RegisterCaptchaHandler(null);
			this.bool_1 = false;
			this.Close();
		}

		// Token: 0x0600F406 RID: 62470 RVA: 0x0021C371 File Offset: 0x0021A571
		public void RequestCaptcha_1(object operation, Callback callback)
		{
			this.method_0(operation, callback).HandleExceptions();
		}

		// Token: 0x0600F407 RID: 62471 RVA: 0x005E2F90 File Offset: 0x005E1190
		public Task method_0(object operation, Callback callback)
		{
			CaptchaHandler.Struct1128 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.captchaHandler_0 = this;
			@struct.operation = operation;
			@struct.callback = callback;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<CaptchaHandler.Struct1128>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F408 RID: 62472 RVA: 0x005E2FE4 File Offset: 0x005E11E4
		public Task<Result<ECaptchaResult>> RequestCaptcha()
		{
			CaptchaHandler.Struct1127 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Result<ECaptchaResult>>.Create();
			@struct.captchaHandler_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<CaptchaHandler.Struct1127>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F409 RID: 62473 RVA: 0x005E3028 File Offset: 0x005E1228
		public Task<Result<ECaptchaResult>> method_1()
		{
			CaptchaHandler.Struct1131 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Result<ECaptchaResult>>.Create();
			@struct.captchaHandler_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<CaptchaHandler.Struct1131>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F40A RID: 62474 RVA: 0x005E306C File Offset: 0x005E126C
		public Task<CaptchaHandler.Class3094<IEnumerable<string>>> method_2(string code, string title, string description, string[] items)
		{
			CaptchaHandler.Struct1129 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<CaptchaHandler.Class3094<IEnumerable<string>>>.Create();
			@struct.captchaHandler_0 = this;
			@struct.code = code;
			@struct.title = title;
			@struct.description = description;
			@struct.items = items;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<CaptchaHandler.Struct1129>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F40B RID: 62475 RVA: 0x005E30D0 File Offset: 0x005E12D0
		public Task<Result<ECaptchaResult>> method_3(IEnumerable<string> items)
		{
			CaptchaHandler.Struct1132 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Result<ECaptchaResult>>.Create();
			@struct.captchaHandler_0 = this;
			@struct.items = items;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<CaptchaHandler.Struct1132>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F40C RID: 62476 RVA: 0x005E311C File Offset: 0x005E131C
		public Task method_4(string errorMessage)
		{
			CaptchaHandler.Struct1130 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.captchaHandler_0 = this;
			@struct.errorMessage = errorMessage;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<CaptchaHandler.Struct1130>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F40D RID: 62477 RVA: 0x005E3168 File Offset: 0x005E1368
		public Task<CaptchaHandler.Class3094<T>> method_5<T>(Task<T> task)
		{
			CaptchaHandler.Struct1133<T> @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<CaptchaHandler.Class3094<T>>.Create();
			@struct.captchaHandler_0 = this;
			@struct.task = task;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<CaptchaHandler.Struct1133<T>>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F40E RID: 62478 RVA: 0x005E31B4 File Offset: 0x005E13B4
		public override void Close()
		{
			if (this.cancellationTokenSource_0 == null)
			{
				return;
			}
			CancellationTokenSource cancellationTokenSource = this.cancellationTokenSource_0;
			this.cancellationTokenSource_0 = null;
			if (!cancellationTokenSource.IsCancellationRequested)
			{
				cancellationTokenSource.Cancel(false);
			}
			cancellationTokenSource.Dispose();
			this.string_1 = string.Empty;
			this._lockScreen.SetActive(false);
			GClass3834 gclass = this.gclass3834_0;
			if (gclass != null)
			{
				gclass.CloseSilent();
			}
			base.Close();
		}

		// Token: 0x0600F40F RID: 62479 RVA: 0x0021C380 File Offset: 0x0021A580
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command.IsCommand(ECommand.Escape) && !base.gameObject.activeSelf)
			{
				this.Close();
				return InputNode.ETranslateResult.Block;
			}
			return InputNode.ETranslateResult.Ignore;
		}

		// Token: 0x0600F410 RID: 62480 RVA: 0x0021C3A2 File Offset: 0x0021A5A2
		public override void TranslateAxes(ref float[] axes)
		{
		}

		// Token: 0x0600F411 RID: 62481 RVA: 0x0021C3A4 File Offset: 0x0021A5A4
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.ShowCursor;
		}

		// Token: 0x0400BAF5 RID: 47861
		private const string string_0 = "captcha/too frequent attempts";

		// Token: 0x0400BAF6 RID: 47862
		[SerializeField]
		private CaptchaWindow _captchaWindow;

		// Token: 0x0400BAF7 RID: 47863
		[SerializeField]
		private GameObject _lockScreen;

		// Token: 0x0400BAF8 RID: 47864
		private Profile profile_0;

		// Token: 0x0400BAF9 RID: 47865
		private ISession iSession;

		// Token: 0x0400BAFA RID: 47866
		private TraderControllerClass traderControllerClass;

		// Token: 0x0400BAFB RID: 47867
		private bool bool_0;

		// Token: 0x0400BAFC RID: 47868
		private bool bool_1;

		// Token: 0x0400BAFD RID: 47869
		private string string_1;

		// Token: 0x0400BAFE RID: 47870
		private CancellationTokenSource cancellationTokenSource_0;

		// Token: 0x0400BAFF RID: 47871
		private GClass3834 gclass3834_0;

		// Token: 0x020035EE RID: 13806
		public class Class3094<T>
		{
			// Token: 0x17003462 RID: 13410
			// (get) Token: 0x06014FF4 RID: 86004 RVA: 0x0025C219 File Offset: 0x0025A419
			public static CaptchaHandler.Class3094<T> CancelledResult
			{
				get
				{
					return new CaptchaHandler.Class3094<T>();
				}
			}

			// Token: 0x06014FF5 RID: 86005 RVA: 0x0025C220 File Offset: 0x0025A420
			public Class3094()
			{
				this.Gparam_0 = default(T);
				this.Cancelled = true;
			}

			// Token: 0x06014FF6 RID: 86006 RVA: 0x0025C23B File Offset: 0x0025A43B
			public Class3094(T result)
			{
				this.Gparam_0 = result;
				this.Cancelled = false;
			}

			// Token: 0x06014FF7 RID: 86007 RVA: 0x0025C251 File Offset: 0x0025A451
			public bool TryGetResult(out T result)
			{
				result = this.Gparam_0;
				return !this.Cancelled;
			}

			// Token: 0x04011B7F RID: 72575
			[NonSerialized]
			public T Gparam_0;

			// Token: 0x04011B80 RID: 72576
			public readonly bool Cancelled;
		}

		// Token: 0x020035EF RID: 13807
		[CompilerGenerated]
		[Serializable]
		public class Class3095
		{
			// Token: 0x06014FFA RID: 86010 RVA: 0x0025C27C File Offset: 0x0025A47C
			public Item method_0(string item)
			{
				return Singleton<ItemFactoryClass>.Instance.GetPresetItem(item);
			}

			// Token: 0x04011B81 RID: 72577
			public static readonly CaptchaHandler.Class3095 class3095_0 = new CaptchaHandler.Class3095();

			// Token: 0x04011B82 RID: 72578
			public static Func<string, Item> func_0;
		}

		// Token: 0x020035F0 RID: 13808
		[CompilerGenerated]
		public class Class3096
		{
			// Token: 0x06014FFC RID: 86012 RVA: 0x0025C291 File Offset: 0x0025A491
			public void method_0(List<string> resultItems)
			{
				this.captchaWindowTaskSource.SetResult(resultItems);
			}

			// Token: 0x06014FFD RID: 86013 RVA: 0x0025C29F File Offset: 0x0025A49F
			public void method_1()
			{
				this.cancellationSourceCache.Cancel(false);
				this.captchaHandler_0.gclass3834_0.OnDecline -= this.method_1;
			}

			// Token: 0x04011B83 RID: 72579
			public TaskCompletionSource<IEnumerable<string>> captchaWindowTaskSource;

			// Token: 0x04011B84 RID: 72580
			public CancellationTokenSource cancellationSourceCache;

			// Token: 0x04011B85 RID: 72581
			public CaptchaHandler captchaHandler_0;
		}

		// Token: 0x020035F1 RID: 13809
		[CompilerGenerated]
		public class Class3097
		{
			// Token: 0x06014FFF RID: 86015 RVA: 0x0025C2D1 File Offset: 0x0025A4D1
			public void method_0()
			{
				this.messageTaskSource.SetResult(true);
			}

			// Token: 0x04011B86 RID: 72582
			public TaskCompletionSource<bool> messageTaskSource;
		}
	}
}
