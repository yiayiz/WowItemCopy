using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using W.BLL;
using W.Model;

namespace WowItemCopy
{
    public partial class Main : Form
    {
        public List<ItemCopyModel> modellist = new List<ItemCopyModel>();
        private bool _busy;
        private string _loadedCharName = "";

        public Main()
        {
            InitializeComponent();
        }

        private async void Main_Load(object sender, EventArgs e)
        {
            cboxTalent.Items.Clear();
            cboxTalent.Items.Add("请选择");
            cboxTalent.Items.Add("第一天赋");
            cboxTalent.Items.Add("第二天赋");
            cboxTalent.Items.Add("第三天赋");
            cboxTalent.SelectedIndex = 0;
            SetBusy(true);
            await InitExcelDataAsync();
        }

        private async Task InitExcelDataAsync()
        {
            try
            {
                var list = await Task.Run(() => ItemCopyMgr.GetReadyCopyItemListFromXls());
                modellist = list;
                var classCount = list.Select(x => x.Class).Distinct().Count();
                var setCount = list.Select(x => new { x.Class, x.Talent, x.IsPVP }).Distinct().Count();
                AppendLog($"当前源库中包含 {classCount} 个职业，{setCount} 套天赋装备，共 {list.Count} 条记录");
            }
            catch (Exception ex)
            {
                modellist = new List<ItemCopyModel>();
                AppendLog("加载数据失败：" + ex.Message);
                MessageBox.Show("加载数据文件失败：\n" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void SetBusy(bool busy)
        {
            _busy = busy;
            var canCopy = !busy && modellist.Count > 0;
            btnSingleCopy.Enabled = canCopy;
            btnAllCopy.Enabled = canCopy;
            btnLoadCharInfo.Enabled = !busy;
        }

        private bool ValidateTalentSelection()
        {
            if (cboxTalent.SelectedIndex < 1)
            {
                MessageBox.Show("请先选择天赋（第一 / 第二 / 第三天赋）。");
                return false;
            }
            return true;
        }

        private int SelectedIsPvp()
        {
            return rbPVP.Checked ? ItemCopyMgr.Pvp : ItemCopyMgr.Pve;
        }

        private string SelectedModeText()
        {
            return (rbPVP.Checked ? "PVP" : "PVE") + " / " + cboxTalent.Text;
        }

        #region 单个复制
        private async void btnPVE_Click(object sender, EventArgs e)
        {
            if (_busy) return;

            var name = tboxName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("请输入角色名");
                return;
            }
            if (!ValidateTalentSelection()) return;
            if (!string.IsNullOrEmpty(_loadedCharName) &&
                !string.Equals(_loadedCharName, name, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("角色名已修改，请重新点击“加载”确认职业和天赋。");
                return;
            }

            var isPvp = SelectedIsPvp();
            var talent = cboxTalent.SelectedIndex;
            SetBusy(true);
            AppendLog($"开始单个复制：{name}（{SelectedModeText()}）");
            try
            {
                var resultStr = await Task.Run(() => ItemCopyMgr.ItemCopy(name, modellist, isPvp, talent));
                AppendLog(resultStr);
            }
            catch (Exception ex)
            {
                AppendLog("ERROR:" + ex);
            }
            finally
            {
                SetBusy(false);
            }
        }
        #endregion

        #region 全部复制
        private async void btnAllCopy_Click(object sender, EventArgs e)
        {
            if (_busy) return;
            if (!ValidateTalentSelection()) return;

            var isPvp = SelectedIsPvp();
            var talent = cboxTalent.SelectedIndex;
            var dialogResult = MessageBox.Show($"确定要覆盖所有 80 级角色？（{SelectedModeText()}）", "确认",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult != DialogResult.Yes) return;

            SetBusy(true);
            AppendLog("开始复制全部角色…");
            try
            {
                IProgress<string> progress = new Progress<string>(AppendLog);
                var summary = await Task.Run(() =>
                {
                    var chars = ItemCopyMgr.GetLevel80Characters();
                    progress.Report("80级角色：" + chars.Count + " 条");
                    var names = chars.Select(x => x.Name.Trim()).ToList();
                    return ItemCopyMgr.ItemCopyAll(names, modellist, isPvp, talent, s => progress.Report(s), CancellationToken.None);
                });
                AppendLog(summary);
            }
            catch (Exception ex)
            {
                AppendLog("ERROR:" + ex);
            }
            finally
            {
                SetBusy(false);
            }
        }
        #endregion

        #region 日志输出
        private void AppendLog(string s)
        {
            if (IsDisposed) return;
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action<string>(AppendLog), s); } catch { }
                return;
            }
            tboxInfo.AppendText(s + Environment.NewLine);
            tboxInfo.SelectionStart = tboxInfo.TextLength;
            tboxInfo.ScrollToCaret();
        }
        #endregion

        #region Talent Information
        private void btnTalentInfo_Click(object sender, EventArgs e)
        {
            MessageBox.Show(@"
ZS:1[武器] 2[狂怒] 3[防护]
QS:1[神圣] 2[防护] 3[惩戒]
LR:1[野兽控制] 2[射击] 3[生存]
DZ:1[刺杀] 2[战斗] 3[敏锐]
MS:1[戒律] 2[神圣] 3[暗影]
DK:1[鲜血] 2[冰霜] 3[邪恶]
SM:1[元素] 2[增强] 3[恢复]
FS:1[奥术] 2[火焰] 3[冰霜]
SS:1[痛苦] 2[恶魔知识] 3[毁灭]
XD:1[平衡] 2[野性战斗] 3[恢复]", "天赋说明",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        #endregion

        private async void tboxLoadChar_Click(object sender, EventArgs e)
        {
            if (_busy) return;
            var name = tboxName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("请输入角色名");
                return;
            }

            SetBusy(true);
            try
            {
                var charEntity = await Task.Run(() => ItemCopyMgr.GetCharacterInfo(name));
                if (charEntity == null)
                {
                    AppendLog("获取角色信息错误：未找到角色 " + name);
                    return;
                }

                var className = TalentMgr.GetClassNameByClassId(charEntity.Class);
                AppendLog($"当前角色等级:{charEntity.Level},职业:{className}");
                cboxClass.Items.Clear();
                cboxClass.Items.Insert(0, className);
                cboxClass.SelectedIndex = 0;
                cboxClass.Enabled = false;

                var talentEntity = TalentMgr.GetAllClassTalent().FirstOrDefault(x => x.ClassName == className);
                if (talentEntity != null)
                {
                    cboxTalent.Items.Clear();
                    cboxTalent.Items.Insert(0, "请选择");
                    cboxTalent.Items.Insert(1, talentEntity.FirstTalent);
                    cboxTalent.Items.Insert(2, talentEntity.SecondTalent);
                    cboxTalent.Items.Insert(3, talentEntity.ThirdTalent);
                    cboxTalent.SelectedIndex = 0;
                    AppendLog($"当前选择的角色使用{talentEntity.TalentTypeNum}套装备");
                }
                _loadedCharName = name;
            }
            catch (Exception ex)
            {
                AppendLog("ERROR:" + ex);
            }
            finally
            {
                SetBusy(false);
            }
        }
    }
}
