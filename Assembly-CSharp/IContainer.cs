using System;
using System.Threading.Tasks;
using JetBrains.Annotations;

// Token: 0x02002009 RID: 8201
public interface IContainer
{
	// Token: 0x0600FE41 RID: 65089
	void HighlightItemViewPosition(ItemContextClass itemContext, [CanBeNull] ItemContextAbstractClass targetItemContext, bool preview);

	// Token: 0x0600FE42 RID: 65090
	void DisableHighlight();

	// Token: 0x0600FE43 RID: 65091
	void DragStarted();

	// Token: 0x0600FE44 RID: 65092
	void DragCancelled();

	// Token: 0x0600FE45 RID: 65093
	bool CanAccept(ItemContextClass itemContext, [CanBeNull] ItemContextAbstractClass targetItemContext, out GStruct153 operation);

	// Token: 0x0600FE46 RID: 65094
	bool CanDrag(ItemContextAbstractClass itemContext);

	// Token: 0x0600FE47 RID: 65095
	Task AcceptItem(ItemContextClass itemContext, [CanBeNull] ItemContextAbstractClass targetItemContext);
}
