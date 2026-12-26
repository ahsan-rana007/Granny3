// dnSpy decompiler from Assembly-CSharp.dll class: ANimBAr
using System;
using UnityEngine;
using UnityEngine.UI;

public class ANimBAr : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
		if (base.gameObject.GetComponent<Image>().fillAmount == 0f)
		{
			this.DialoguesOff();
		}
	}

	public void DialoguesOff()
	{
		Time.timeScale = 1f;
		this.RewardDialogue.SetActive(false);
		GameManager.instance.LevelFail();
		base.gameObject.GetComponent<Animator>().enabled = false;
		base.gameObject.GetComponent<ANimBAr>().enabled = false;
	}

	public GameObject RewardDialogue;
}
