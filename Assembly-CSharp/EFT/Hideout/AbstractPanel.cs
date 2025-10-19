using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using EFT.UI;

namespace EFT.Hideout
{
	// Token: 0x0200140C RID: 5132
	public abstract class AbstractPanel<T> : UIElement, GInterface257, GInterface489, IDisposable
	{
		// Token: 0x1700189F RID: 6303
		// (get) Token: 0x0600A4ED RID: 42221 RVA: 0x001E58A4 File Offset: 0x001E3AA4
		// (set) Token: 0x0600A4EE RID: 42222 RVA: 0x001E58AC File Offset: 0x001E3AAC
		public T Info { get; set; }

		// Token: 0x170018A0 RID: 6304
		// (get) Token: 0x0600A4EF RID: 42223 RVA: 0x001E58B5 File Offset: 0x001E3AB5
		// (set) Token: 0x0600A4F0 RID: 42224 RVA: 0x001E58BD File Offset: 0x001E3ABD
		public ELevelType LevelType { get; set; }

		// Token: 0x170018A1 RID: 6305
		// (get) Token: 0x0600A4F1 RID: 42225 RVA: 0x001E58C6 File Offset: 0x001E3AC6
		// (set) Token: 0x0600A4F2 RID: 42226 RVA: 0x001E58CE File Offset: 0x001E3ACE
		public Stage Stage { get; set; }

		// Token: 0x170018A2 RID: 6306
		// (get) Token: 0x0600A4F3 RID: 42227 RVA: 0x001E58D7 File Offset: 0x001E3AD7
		// (set) Token: 0x0600A4F4 RID: 42228 RVA: 0x001E58DF File Offset: 0x001E3ADF
		public RelatedData RelatedData { get; set; }

		// Token: 0x170018A3 RID: 6307
		// (get) Token: 0x0600A4F5 RID: 42229 RVA: 0x001E58E8 File Offset: 0x001E3AE8
		// (set) Token: 0x0600A4F6 RID: 42230 RVA: 0x001E58F0 File Offset: 0x001E3AF0
		public AreaData AreaData { get; set; }

		// Token: 0x170018A4 RID: 6308
		// (get) Token: 0x0600A4F7 RID: 42231 RVA: 0x001E58F9 File Offset: 0x001E3AF9
		// (set) Token: 0x0600A4F8 RID: 42232 RVA: 0x001E5901 File Offset: 0x001E3B01
		public InventoryController InventoryController { get; set; }

		// Token: 0x170018A5 RID: 6309
		// (get) Token: 0x0600A4F9 RID: 42233 RVA: 0x001E590A File Offset: 0x001E3B0A
		// (set) Token: 0x0600A4FA RID: 42234 RVA: 0x001E5912 File Offset: 0x001E3B12
		public ISession Session { get; set; }

		// Token: 0x0600A4FB RID: 42235 RVA: 0x004EFE70 File Offset: 0x004EE070
		public virtual Task Show(RelatedData relatedData, Stage stage, ELevelType levelType, AreaData areaData, InventoryController inventoryController, ISession session)
		{
			AbstractPanel<T>.Struct661 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.abstractPanel_0 = this;
			@struct.relatedData = relatedData;
			@struct.stage = stage;
			@struct.levelType = levelType;
			@struct.areaData = areaData;
			@struct.inventoryController = inventoryController;
			@struct.session = session;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<AbstractPanel<T>.Struct661>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A4FC RID: 42236
		public abstract Task ShowContents();

		// Token: 0x0600A4FD RID: 42237
		public abstract void SetInfo();

		// Token: 0x0600A4FE RID: 42238 RVA: 0x001E591B File Offset: 0x001E3B1B
		public AbstractPanel()
		{
		}

		// Token: 0x0600A4FF RID: 42239 RVA: 0x001E5923 File Offset: 0x001E3B23
		[CompilerGenerated]
		public void method_0(bool silent)
		{
			this.SetInfo();
		}

		// Token: 0x0400856E RID: 34158
		[CompilerGenerated]
		private T gparam_0;

		// Token: 0x0400856F RID: 34159
		[CompilerGenerated]
		private ELevelType elevelType_0;

		// Token: 0x04008570 RID: 34160
		[CompilerGenerated]
		private Stage stage_0;

		// Token: 0x04008571 RID: 34161
		[CompilerGenerated]
		private RelatedData relatedData_0;

		// Token: 0x04008572 RID: 34162
		[CompilerGenerated]
		private AreaData areaData_0;

		// Token: 0x04008573 RID: 34163
		[CompilerGenerated]
		private InventoryController inventoryController_0;

		// Token: 0x04008574 RID: 34164
		[CompilerGenerated]
		private ISession iSession;
	}
}
