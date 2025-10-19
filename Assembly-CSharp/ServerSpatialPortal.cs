using System;
using System.Collections.Generic;
using EFT.Interactive;
using UnityEngine;

// Token: 0x0200050A RID: 1290
public class ServerSpatialPortal : MonoBehaviour, ISpatialPortal
{
	// Token: 0x17000745 RID: 1861
	// (get) Token: 0x06002AB0 RID: 10928 RVA: 0x0019310F File Offset: 0x0019130F
	public int Id
	{
		get
		{
			return this._id;
		}
	}

	// Token: 0x06002AB1 RID: 10929 RVA: 0x00193117 File Offset: 0x00191317
	public Vector3 Center()
	{
		return base.transform.position;
	}

	// Token: 0x06002AB2 RID: 10930 RVA: 0x00193124 File Offset: 0x00191324
	public void Start()
	{
		if (this._connectedDoor == null)
		{
			this._alwaysOpen = true;
		}
	}

	// Token: 0x06002AB3 RID: 10931 RVA: 0x0019313B File Offset: 0x0019133B
	public bool IsOpen()
	{
		return this._alwaysOpen || this._connectedDoor.Door.DoorState == EDoorState.Open;
	}

	// Token: 0x06002AB4 RID: 10932 RVA: 0x0019315A File Offset: 0x0019135A
	public void SetId(int portalId)
	{
		this._id = portalId;
	}

	// Token: 0x06002AB5 RID: 10933 RVA: 0x00193163 File Offset: 0x00191363
	public void SetPosition(Vector3 center)
	{
		base.transform.position = center;
	}

	// Token: 0x06002AB6 RID: 10934 RVA: 0x00193171 File Offset: 0x00191371
	public void AlwaysOpen()
	{
		this._alwaysOpen = true;
	}

	// Token: 0x06002AB7 RID: 10935 RVA: 0x0019317A File Offset: 0x0019137A
	public void SetDoorConnector(NavMeshDoorLink possibleDoor)
	{
		this._connectedDoor = possibleDoor;
		this._alwaysOpen = false;
	}

	// Token: 0x06002AB8 RID: 10936 RVA: 0x003217A0 File Offset: 0x0031F9A0
	public void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.yellow;
		Gizmos.DrawSphere(base.transform.position, 0.09f);
		if (this._alwaysOpen)
		{
			Gizmos.color = Color.yellow;
		}
		else
		{
			Gizmos.color = Color.blue;
		}
		Gizmos.DrawWireSphere(base.transform.position, 0.1f);
	}

	// Token: 0x04002205 RID: 8709
	public List<int> ConnectedRoomsId;

	// Token: 0x04002206 RID: 8710
	[SerializeField]
	private int _id;

	// Token: 0x04002207 RID: 8711
	[SerializeField]
	private bool _alwaysOpen;

	// Token: 0x04002208 RID: 8712
	[SerializeField]
	private NavMeshDoorLink _connectedDoor;
}
