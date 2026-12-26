// dnSpy decompiler from Assembly-CSharp.dll class: pick_points
using System;
using UnityEngine;

public class pick_points : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	private void wait_win()
	{
		GameManager.instance.Level_Complete_Dialogbox.SetActive(true);
	}

	private void coins_disable()
	{
		this.bag.SetActive(false);
	}

	private void OnTriggerEnter(Collider other)
	{
		MonoBehaviour.print("hereeeee");
		if (other.gameObject.tag == "points")
		{
			this.chest.GetComponent<Animator>().enabled = true;
			int @int = PlayerPrefs.GetInt("UnlockLevels");
			if (@int < GameManager.instance.uservalue + 1)
			{
				PlayerPrefs.SetInt("UnlockLevels", GameManager.instance.uservalue + 1);
			}
			base.Invoke("wait_win", 4f);
			base.Invoke("coins_disable", 3.6f);
		}
		else if (other.gameObject.tag == "point2")
		{
			this.chest2.GetComponent<Animator>().enabled = true;
			this.Treasure3.SetActive(true);
			base.Invoke("coins_disable", 3.6f);
		}
		else if (other.gameObject.tag == "point3")
		{
			this.chest3.GetComponent<Animator>().enabled = true;
			int int2 = PlayerPrefs.GetInt("UnlockLevels");
			if (int2 < GameManager.instance.uservalue + 1)
			{
				PlayerPrefs.SetInt("UnlockLevels", GameManager.instance.uservalue + 1);
			}
			base.Invoke("wait_win", 4f);
			base.Invoke("coins_disable", 3.6f);
		}
		else if (other.gameObject.tag == "point4")
		{
			this.chest4.GetComponent<Animator>().enabled = true;
			base.Invoke("coins_disable", 3.6f);
			this.Treasure5.SetActive(true);
		}
		else if (other.gameObject.tag == "point5")
		{
			this.chest5.GetComponent<Animator>().enabled = true;
			int int3 = PlayerPrefs.GetInt("UnlockLevels");
			if (int3 < GameManager.instance.uservalue + 1)
			{
				PlayerPrefs.SetInt("UnlockLevels", GameManager.instance.uservalue + 1);
			}
			base.Invoke("wait_win", 4f);
			base.Invoke("coins_disable", 3.6f);
		}
		else if (other.gameObject.tag == "point6")
		{
			this.chest6.GetComponent<Animator>().enabled = true;
			base.Invoke("coins_disable", 3.6f);
			this.Treasure7.SetActive(true);
		}
		else if (other.gameObject.tag == "point7")
		{
			this.chest7.GetComponent<Animator>().enabled = true;
			int int4 = PlayerPrefs.GetInt("UnlockLevels");
			if (int4 < GameManager.instance.uservalue + 1)
			{
				PlayerPrefs.SetInt("UnlockLevels", GameManager.instance.uservalue + 1);
			}
			base.Invoke("wait_win", 4f);
			base.Invoke("coins_disable", 3.6f);
		}
	}

	public Transform chest;

	public Transform chest2;

	public Transform chest3;

	public Transform chest4;

	public Transform chest5;

	public Transform chest6;

	public Transform chest7;

	public GameObject bag;

	public GameObject bag2;

	public GameObject bag3;

	public GameObject bag4;

	public GameObject bag5;

	public GameObject bag6;

	public GameObject bag7;

	public GameObject Treasure3;

	public GameObject Treasure5;

	public GameObject Treasure7;
}
