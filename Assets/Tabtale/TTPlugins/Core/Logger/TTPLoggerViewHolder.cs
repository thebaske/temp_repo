using UnityEngine.UI;
using System.Linq;

namespace Tabtale.TTPlugins
{
	public class TTPLoggerViewHolder : TTPAbstractViewsHolder
	{
		public LayoutElement layoutElement;
		public Text nameText;

		public Button expandButton;
		
		public Text buttonText;
		public override void CollectViews()
		{
			base.CollectViews();
			layoutElement = root.GetComponent<LayoutElement>();
			var mainPanel = root.GetChild(0);
			nameText = mainPanel.Find("LogMessagePanel/MessageText").GetComponent<Text>();
			expandButton = mainPanel.Find("LogMessagePanel/expandButton").GetComponent<Button>();
			buttonText = expandButton.GetComponentInChildren<Text>();
		}

		public void UpdateViews(TTPLogEventData dataModel)
		{
			
			UpdateView(dataModel);
			expandButton.onClick.RemoveAllListeners(); 
			expandButton.onClick.AddListener(() => OnClick(dataModel));
				
		}

		private void UpdateView(TTPLogEventData data)
		{
			var parameterCount = data.Parameters.Count;
			var message = data.Message;
			
			if (parameterCount == 0)
			{
				buttonText.text = "";
			}
			else
			{
				if (data.Expanded)
				{
					message += "\n" + string.Join("\n", data.Parameters.Select(kvp => $"{kvp.Key}: {kvp.Value}"));
					buttonText.text = "-";
				}
				else
				{
					buttonText.text = "+";
				}
			}
			nameText.text = message;
			if (data.Expanded)
			{
				layoutElement.preferredHeight = 60f + (parameterCount * 50);
			}
			else
			{
				layoutElement.preferredHeight = 60f;
			}
		}
		private void OnClick(TTPLogEventData data)
		{
			data.Expanded = !data.Expanded;
			UpdateView(data);
		}
	}
}


