using System;
using System.Threading.Tasks;
using EFT.Hideout;
using EFT.InventoryLogic;

// Token: 0x0200140B RID: 5131
public interface GInterface257 : GInterface489, IDisposable
{
	// Token: 0x0600A4EC RID: 42220
	Task Show(RelatedData info, Stage stage, ELevelType levelType, AreaData areaData, InventoryController inventoryController, ISession session);
}
