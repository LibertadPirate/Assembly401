using System;
using EFT.UI.DragAndDrop;

// Token: 0x0200080E RID: 2062
public class ArenaEftItemTransferStashGridView : GridView
{
	// Token: 0x0600438C RID: 17292 RVA: 0x0037975C File Offset: 0x0037795C
	public override bool CanAccept(ItemContextClass itemContext, ItemContextAbstractClass targetItemContext, out GStruct153 operation)
	{
		GClass3461 gclass = targetItemContext as GClass3461;
		if (gclass != null && gclass.IsSelected)
		{
			operation = default(GStruct153);
			return false;
		}
		return base.CanAccept(itemContext, targetItemContext, out operation);
	}
}
