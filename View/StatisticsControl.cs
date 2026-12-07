using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Yugi_Poc_GameShop.View
{
    internal partial class StatisticsControl : Yugi_Poc_GameShop.View.YgoControl
    {
        private readonly YgoGameShopForm _form;
        private readonly Context _context;

        public StatisticsControl(YgoGameShopForm form, Context context)
        {
            InitializeComponent();
            _form = form;
            _context = context;
        }

        public override void Reset()
        {
            var statistics = _context.GetStatistics();
            RecordsLabel.Text = $"Games Won: {statistics.Wins} - Loss: {statistics.Losses} - Draw: {statistics.Draws}";
            TotalWonCardsLabel.Text = $"Total cards won in battles: {statistics.TotalCards}";
            YKStreakLabel.Text = $"Yugi/Kaiba last game: {statistics.YKLastGame} - Streak: {statistics.YKStreak}";
            JStreakLabel.Text = $"Joey last game: {statistics.JLastGame} - Streak: {statistics.JStreak}";
            if (statistics.JStarted)
            {
                JLevelsLabel.Text = $"Joey level: {statistics.JLevel} - Internal level: {statistics.JInternalLevel}";
            }
            else
            {
                JLevelsLabel.Text = "No Joey game started";
            }
            var previous = statistics.JPreviousGamesCards ? "enabled" : "disabled";
            var forbidden = statistics.JForbiddenCards ? "removed" : "allowed";
            JOptionsLabel.Text = $"Joey previous game cards: {previous} - Forbidden cards: {forbidden}";
            GameOptionsLabel.Text = $"Music and sound volume {statistics.Volume}/15 - Video mode: {statistics.VideoMode}";
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            Reset();
            _form.BackMenu();
        }
    }
}
