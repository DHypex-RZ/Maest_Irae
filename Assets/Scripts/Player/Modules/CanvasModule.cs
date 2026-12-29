using TMPro;
using Structure;
using UnityEngine;
using UnityEngine.UI;
using Option = Player.Modules.UpgradeModule.Option;

namespace Player.Modules
{
	public class CanvasModule: ModuleController
	{
		[SerializeField] internal GameObject upgradeMenu;
		[SerializeField] Button healOption;
		[SerializeField] Button healthOption;
		[SerializeField] Button attackOption;
		[SerializeField] Button specialOption;
		[SerializeField] Button continueButton;
		[SerializeField] TMP_Text selectionPrompt;
		[SerializeField] TMP_Text attackDescription;
		[SerializeField] TMP_Text specialDescription;
		[SerializeField] ButtonStruct basicLeftButton;
		[SerializeField] ButtonStruct basicRightButton;
		[SerializeField] ButtonStruct specialRightButton;
		[SerializeField] ButtonStruct specialLeftButton;
		[SerializeField] TMP_Text healthValue;
		[SerializeField] TMP_Text chargeValue;
		[SerializeField] Image healthBar;
		[SerializeField] Image chargeBar;
		[SerializeField] Image leftRange;
		[SerializeField] Image rightRange;

		void LateUpdate() => UpdateRangeIndicators();

		void UpdateRangeIndicators()
		{
			if (!leftRange && !rightRange) return;

			bool visible = TryGetComponent(out AttackModule attack) && controller.CanAttack;
			if (leftRange) leftRange.enabled = visible;
			if (rightRange) rightRange.enabled = visible;
			if (!visible) return;

			if (leftRange && leftRange.isActiveAndEnabled)
				leftRange.color = attack.FindTarget(Vector2.left, out _) ? Color.red : Color.gray;
			if (rightRange && rightRange.isActiveAndEnabled)
				rightRange.color = attack.FindTarget(Vector2.right, out _) ? Color.red : Color.gray;
		}

		internal void DisplayCharge(int count, int requirement)
		{
			if (chargeValue) chargeValue.text = $"{count} / {requirement}";
			if (chargeBar) chargeBar.fillAmount = requirement > 0 ? (float)count / requirement : 0f;
		}

		internal void DisplayHealth(int total, int fill)
		{
			if (healthValue) healthValue.text = $"{fill} / {total}";
			if (healthBar) healthBar.fillAmount = total > 0 ? Mathf.Clamp01((float)fill / total) : 0f;
		}

		internal void ActiveButtons(bool active)
		{
			specialLeftButton.SetActive(active);
			specialRightButton.SetActive(active);
		}

		internal void ShowOptions(bool canUpgradeAttack, bool canUpgradeSpecial)
		{
			continueButton.gameObject.SetActive(false);
			upgradeMenu.SetActive(true);
			foreach (Button option in upgradeMenu.GetComponentsInChildren<Button>())
			{
				option.interactable = (option != attackOption || canUpgradeAttack) &&
				                      (option != specialOption || canUpgradeSpecial);
				option.GetComponent<CanvasGroup>().alpha = option.interactable ? 1f : .55f;
			}
			selectionPrompt.text = "Elige una mejora";
			attackDescription.text = canUpgradeAttack ? "+1 de daño" : "Nivel máximo";
			specialDescription.text = canUpgradeSpecial ? "1 baja menos de carga" : "Nivel máximo";
			healOption.Select();
		}

		internal void ShowSelection(Option? choice)
		{
			Button selected = choice switch
			{
				Option.Heal => healOption,
				Option.Health => healthOption,
				Option.Attack => attackOption,
				Option.Special => specialOption,
				_ => null
			};
			selectionPrompt.text = selected ? "Cambia tu elección o pulsa Continuar" : "Elige una mejora";
			foreach (Button option in upgradeMenu.GetComponentsInChildren<Button>())
			{
				if (option == continueButton || !option.interactable) continue;
				option.GetComponent<CanvasGroup>().alpha = !selected || option == selected ? 1f : .7f;
			}
			continueButton.gameObject.SetActive(selected != null);
		}

		internal void OpenControls()
		{
			basicLeftButton.SetActive(true);
			basicRightButton.SetActive(true);
			GetComponent<SpecialModule>().RefreshSpecial();
		}

		internal void CloseControls()
		{
			if (leftRange) leftRange.enabled = false;
			if (rightRange) rightRange.enabled = false;
			basicLeftButton.SetActive(false);
			basicRightButton.SetActive(false);
			ActiveButtons(false);
		}

		void OnDisable() => CloseControls();
	}
}
