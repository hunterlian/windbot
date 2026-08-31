using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using WindBot.Game;

namespace WindBot.Game.AI
{
    public static class DecisionPrompt
    {
        private static bool Enabled
        {
            get { return Config.GetBool("Confirm", false); }
        }

        public static bool ConfirmBoolean(string title, string detail, bool proposed)
        {
            if (!Enabled)
                return proposed;

            string message = detail + Environment.NewLine + Environment.NewLine
                + "WindBot 建議：" + (proposed ? "是" : "否")
                + Environment.NewLine + "按「是／否」可改選；按取消沿用建議。";
            DialogResult result = MessageBox.Show(message, title, MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button3);
            if (result == DialogResult.Yes)
                return true;
            if (result == DialogResult.No)
                return false;
            return proposed;
        }

        public static int ChooseOption(string title, IList<string> options, int proposed, bool allowNone)
        {
            if (!Enabled || options == null || options.Count == 0)
                return proposed;

            using (Form form = new Form())
            using (Label label = new Label())
            using (ListBox list = new ListBox())
            using (FlowLayoutPanel buttons = new FlowLayoutPanel())
            using (Button accept = new Button())
            using (Button keep = new Button())
            {
                form.Text = title;
                form.StartPosition = FormStartPosition.CenterScreen;
                form.ClientSize = new Size(680, 420);
                form.MinimizeBox = false;
                form.MaximizeBox = false;
                form.TopMost = true;

                label.Text = "選擇這次要執行的合法操作。取消會沿用 WindBot 原本建議。";
                label.Dock = DockStyle.Top;
                label.Height = 42;
                label.Padding = new Padding(8);

                list.Dock = DockStyle.Fill;
                list.Font = new Font("Microsoft JhengHei UI", 10F);
                if (allowNone)
                    list.Items.Add("[-1] 不執行／不連鎖");
                for (int i = 0; i < options.Count; ++i)
                    list.Items.Add("[" + i + "] " + options[i]);

                int proposedRow = proposed + (allowNone ? 1 : 0);
                if (proposed < 0 && allowNone)
                    proposedRow = 0;
                if (proposedRow < 0 || proposedRow >= list.Items.Count)
                    proposedRow = 0;
                list.SelectedIndex = proposedRow;

                buttons.Dock = DockStyle.Bottom;
                buttons.Height = 48;
                buttons.FlowDirection = FlowDirection.RightToLeft;
                buttons.Padding = new Padding(8);

                accept.Text = "執行選擇";
                accept.Width = 110;
                accept.DialogResult = DialogResult.OK;
                keep.Text = "沿用建議";
                keep.Width = 110;
                keep.DialogResult = DialogResult.Cancel;
                buttons.Controls.Add(accept);
                buttons.Controls.Add(keep);

                form.Controls.Add(list);
                form.Controls.Add(label);
                form.Controls.Add(buttons);
                form.AcceptButton = accept;
                form.CancelButton = keep;

                if (form.ShowDialog() != DialogResult.OK)
                    return proposed;
                if (allowNone && list.SelectedIndex == 0)
                    return -1;
                return list.SelectedIndex - (allowNone ? 1 : 0);
            }
        }

        public static int ChooseChain(IList<ClientCard> cards, IList<bool> forces, int proposed)
        {
            IList<string> options = new List<string>();
            bool allowNone = true;
            for (int i = 0; i < cards.Count; ++i)
            {
                ClientCard card = cards[i];
                if (forces != null && i < forces.Count && forces[i])
                    allowNone = false;
                string name = card == null || String.IsNullOrEmpty(card.Name)
                    ? "未知卡片 #" + (card == null ? 0 : card.Id)
                    : card.Name;
                options.Add(name + "（位置：" + (card == null ? "?" : card.Location.ToString()) + "）");
            }
            return ChooseOption("ChatGPT 半自動：是否連鎖", options, proposed, allowNone);
        }
    }
}
