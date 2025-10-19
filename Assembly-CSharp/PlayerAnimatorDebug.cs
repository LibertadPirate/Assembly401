using System;
using UnityEngine;

// Token: 0x020006FC RID: 1788
public class PlayerAnimatorDebug : MonoBehaviour
{
	// Token: 0x06003AE7 RID: 15079 RVA: 0x0019E892 File Offset: 0x0019CA92
	public void Start()
	{
		this._a = base.GetComponent<Animator>();
	}

	// Token: 0x06003AE8 RID: 15080 RVA: 0x00358234 File Offset: 0x00356434
	public void Update()
	{
		if (this._a == null)
		{
			this._a = base.GetComponent<Animator>();
			return;
		}
		KeyCodeAnimatorParameter[] keys = this.Keys;
		for (int i = 0; i < keys.Length; i++)
		{
			keys[i].ProcessInput(this._a);
		}
	}

	// Token: 0x04002F87 RID: 12167
	public KeyCodeAnimatorParameter[] Keys;

	// Token: 0x04002F88 RID: 12168
	public Animator _a;
}
