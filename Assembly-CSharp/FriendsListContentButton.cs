using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000804 RID: 2052
public class FriendsListContentButton : Button
{
	// Token: 0x0600432F RID: 17199 RVA: 0x001A468E File Offset: 0x001A288E
	public void UpdateStatus(bool status)
	{
		this._connectedGameObject.SetActive(status);
		this._buttonLabel.text = (status ? "-" : "+");
	}

	// Token: 0x04003700 RID: 14080
	[SerializeField]
	private GameObject _connectedGameObject;

	// Token: 0x04003701 RID: 14081
	[SerializeField]
	private CustomTextMeshProUGUI _buttonLabel;
}
