using System;
using System.Collections.Generic;
using KSP.Localization;
using UnityEngine;

internal static class RVText
{
    static bool? chosen;
    internal static bool Chinese=>chosen??(Localizer.CurrentLanguage??"").StartsWith("zh",StringComparison.OrdinalIgnoreCase);
    internal static void Set(bool language)=>chosen=language;
    static readonly Dictionary<string,string> ChineseLabels=new Dictionary<string,string>(StringComparer.Ordinal)
    {
        {"Thrust levers | Drag along the track or vertically","油门杆 | 左键沿滑槽或上下拖动"},
        {"Drag to fly | Pull down to pitch up","按住左键操纵 | 下拉抬头，左右滚转"},
        {"Throttle ","油门 "},
        {"Pitch ","俯仰 "},
        {"Roll ","滚转 "},
        {"Disconnect automatic thrust first","请先断开自动油门或自动驾驶"},
        {"Pull past 40% for manual override","操纵量超过 40% 可接手驾驶"},
        {"Select the pilot seat for this control","请先坐到对应驾驶座"},
        {"Pitch trim | Nose up / down","俯仰配平 | 抬头 / 低头"},
        {"Release SAS and autopilot to trim","请先关闭 SAS 和自动驾驶再调配平"},
        {"Engine 1 | Idle / cutoff","1 号发动机 | 慢车或断油"},
        {"Engine 2 | Idle / cutoff","2 号发动机 | 慢车或断油"},
        {"Throttles","看油门"},
        {"Sidestick","看侧杆"},
        {"Yoke","看驾驶盘"},
        {"Look ahead","看前方"},
        {"Reverse thrust levers","反推手柄（两侧联动）"},
        {"Reduce speed before lowering the nose or visor.","请先减速，再放下机头或风挡罩。"},
        {"Autothrottle is outside its operating envelope.","当前飞行状态超出了自动油门的工作范围。"},
        {"Control inhibited in the current configuration.","当前构型下无法执行此操作。"},
        {"Close 1L fully before changing the stairs selection.","请先完全关闭左前舱门，再调整登机梯。"},
        {"Service slide before closing this exit.","请先收回并重新打包滑梯，再关闭舱门。"},
        {"Stop on wheels, set brakes, shut down and unload the tail skid.","请在地面停稳、刹车并关闭发动机，确保尾橇不受力。"},
        {"Stop on wheels, set brakes, close throttles and shut down.","请在地面停稳、刹车、收回油门并关闭发动机。"},
        {"Tail skid cartridge replaced.","已更换尾橇吸能筒。"},
        {"Tail skid inspected.","尾橇检查完毕。"},
        {"Trim ","配平油量 "},
        {"FWD","向前"},
        {"AUTO","自动"},
        {"AFT","向后"},
        {"RH ","加力 "},
        {" CUT"," 断油"},
        {" RUN"," 供油"},
        {" OFF"," 关"},
        {" ON"," 开"},
        {" ARM"," 预位"},
        {"UP","收起"},
        {"VIS/0","降罩/0°"},
        {"Manual","手动操纵"},
        {"Unavailable","暂不可用"},
        {"Invalid controls","操纵输入异常"},
        {"Physics timestep","物理步长过大"},
        {"Inactive","未启用"},
        {"Control unavailable","当前无操纵权"},
        {"ALT / HDG / GS","高度、航向、地速保持"},
        {"Fuel switch","供油开关"},
        {"ALT ","高度 "},
        {"HDG ","航向 "},
        {"GS ","地速 "},
        {"STEEP APPR | ","陡峭进近 | "},
        {"1L stairs: selected","左前登机梯已选用"},
        {"1L stairs: off","左前登机梯已停用"},
        {"Serviceable","正常"},
        {"Speed brake","减速板"},
        {"Flaps extend","放出襟翼"},
        {"Flaps retract","收回襟翼"},
        {"Sidestick priority / disconnect","侧杆优先权或断开自动驾驶"},
        {"Upper ECAM intensity","上部 ECAM 亮度"},
        {"Lower ECAM intensity","下部 ECAM 亮度"},
        {"Airframe unavailable","机体不可用"},
        {"RUN","运行中"},
        {"CUTOFF","停机"},
        {"STOWED","已收起"},
        {"DEPLOYED","已展开"},
        {"TRANSIT","动作中"},
        {"Show controls","显示操作点"},
        {"Hide controls","隐藏操作点"},
        {"Raise / lower HUD","升起或放下平视显示器"},
        {"HUD combiner lock","平视显示器反射镜锁"},
        {"HUD brightness","平视显示器亮度"},
        {"HUD declutter","精简平视显示"},
        {"HUD flight director","平视飞行指引"},
        {"CDU 6R  |  Request ATC clearance","CDU 6R 请求空管放行"},
        {"Engine master","发动机主开关"},
        {"Engines","发动机"},
        {"Engine start / cutoff","启动或关闭发动机"},
        {"A380 flap selector","A380 襟翼手柄"},
        {"Inboard thrust reversers","内侧发动机反推"},
        {"Nose and visor down","放下机头和风挡罩"},
        {"Nose and visor up","升起机头和风挡罩"},
        {"Standby nose lowering","备用机头下放"},
        {"Warning reset","警报复位"},
        {"Flight director","飞行指引"},
        {"Standby","待命"},
        {"ReCivil airport selector unavailable","ReCivil 机场选择器不可用"},
        {"Flight","飞行"},
        {"Ground","地面"},
        {"Lights","灯光"},
        {"Close","关闭"},
        {"Flight deck","驾驶舱面板"},
        {"Engine cutoff","关闭发动机"},
        {"Engine start","启动发动机"},
        {"Start / shut down engines","启动或关闭发动机"},
        {"Engine start commanded","已发出发动机启动指令"},
        {"Service the evacuation slides first","请先收回并重新打包滑梯"},
        {"Close all exterior doors first","请先关闭所有外部舱门"},
        {"Engine start blocked by conflicting aerodynamic providers","气动模组冲突，已阻止发动机启动"},
        {"Annunciator","警报"},
        {"ATC","空管"},
        {"Autopilot hold / disconnect","自动驾驶保持或断开"},
        {"Explore cabin","探索客舱"},
        {"Extend flaps","放下襟翼"},
        {"Retract flaps","收起襟翼"},
        {"Open / close boarding doors","开关登机门"},
        {"Toggle landing gear","收放起落架"},
        {"Toggle speed brakes","收放减速板"},
        {"View numpad keys","数字小键盘视角键"},
        {"1L stairs","左前登机梯"},
        {"Aerodynamics","气动力"},
        {"Airframe damage","机体损伤"},
        {"Anti-collision beacon","防撞信标灯"},
        {"Aural warnings","语音警告"},
        {"Cabin brightness","客舱亮度"},
        {"Concorde nose / visor","协和式机头和风挡罩"},
        {"Concorde sound effects","协和式音效"},
        {"Estimated CG","估算重心"},
        {"Forward ACT","前辅助油箱"},
        {"Ground services / slides","地面服务和滑梯"},
        {"Inspect / replace tail skid","检查或更换尾撬"},
        {"Inspect and service tail skid","检查并维护尾撬"},
        {"Landing lights","着陆灯"},
        {"Livery","涂装"},
        {"Navigation lights","航行灯"},
        {"Next livery","下一款涂装"},
        {"Nose / visor","机头和风挡罩"},
        {"Open / close flight deck door","开关驾驶舱门"},
        {"Previous livery","上一款涂装"},
        {"Rear centre tank","后中央油箱"},
        {"ReAtmo wind with FAR","在 FAR 中使用 ReAtmo 风场"},
        {"Reversers","反推装置"},
        {"STEEP APPR","陡降进近"},
        {"Tail skid","尾撬"},
        {"Taxi light","滑行灯"},
        {"Toggle cargo loading view","切换货舱装载视图"},
        {"Toggle reverse thrust","开关反推"},
        {"Toggle steep approach","切换陡降进近"},
        {"Trim tank","配平油箱"},
        {"Captain","机长"},
        {"First officer","副驾驶"},
        {"Cabin","客舱"},
        {"Flight controls","恢复飞行操纵"},
        {"Stand & walk","起身行走"},
        {"Walk","行走"},
        {"Step clear","让开门口"},
        {"Shut door","关驾驶舱门"},
        {"Open door","开驾驶舱门"},
        {"Zoom +","放大"},
        {"Zoom -","缩小"},
        {"WASD  Q/E height  Shift fast  RMB / MMB look","WASD 移动　Q/E 升降　Shift 快走　右键或中键环视"},
        {"Release movement keys","请松开移动按键"},
        {"Flight controls active  /  RMB or MMB drag","飞行操纵已启用　右键或中键拖动环视"},
        {"Exit view","退出舱内"},
        {"EXTERIOR","外部灯光"},
        {"INTERIOR","内部灯光"},
        {"Position","航行灯"},
        {"Anti-collision","防撞灯"},
        {"White strobe","白色频闪灯"},
        {"Landing","着陆灯"},
        {"Taxi","滑行灯"},
        {"Runway turnoff","跑道转弯灯"},
        {"Wing inspection","机翼检查灯"},
        {"Tail logo","垂尾标志灯"},
        {"Cabin lights","客舱灯"},
        {"Taxi and turnoff require ground contact and gear down.","滑行灯与转弯灯需要机轮接地并放下起落架。"},
        {"Taxi and turnoff beams require gear down.","放下起落架后方可使用滑行灯与转弯灯。"},
        {"DEPARTURE","出发"},
        {"EMERGENCY SLIDES","应急滑梯"},
        {"Open the required exits first. Select only clear exits. Boarding leaves slides stowed.","请先打开所需出口。只选择外侧没有障碍的舱门。正常登机时滑梯保持收起。"},
        {"Deploy selected slides","展开所选滑梯"},
        {"Ground crew | remove and repack","地勤收回并打包滑梯"},
        {"ReCivil airports","ReCivil 机场"},
        {"Open exits","打开舱门"},
        {"Close exits","关闭舱门"},
        {"Open flight deck door","打开驾驶舱门"},
        {"Close flight deck door","关闭驾驶舱门"},
        {"Step clear of door | Reverse","请让开门口，可反向操作"},
        {"Step clear of flight deck door | Reverse","请离开驾驶舱门口，可反向操作"},
        {"Request clearance","请求放行"},
        {"Request ATC clearance","请求空管放行"},
        {"No clearance","尚未获准放行"},
        {"Tower offline","塔台未连接"},
        {"Transmitting","正在发送"},
        {"Captain seat","机长座位"},
        {"Aircraft tutorial","飞机教程"},
        {"A/P DISCONNECT","断开自动驾驶"},
        {"A/P HOLD CURRENT","自动驾驶保持当前状态"},
        {"Flight engineer seat","飞行工程师座位"},
        {"Panel dimmer","仪表亮度"},
        {"Flood on","泛光灯开"},
        {"Flood off","泛光灯关"},
        {"Flight information","航班信息"},
        {"Switch off screen","关闭屏幕"},
        {"Reset display","重置显示"},
        {"Welcome screen","欢迎画面"},
        {"Open overhead bin","打开行李架"},
        {"Close overhead bin","关闭行李架"},
        {"Window shade","遮阳板"},
        {"Tray table","小桌板"},
        {"Sit","入座"},
        {"Occupied","座位已占用"},
        {"Open the suite panel","请先打开套间隔板"},
        {"Open suite panel","打开隔板"},
        {"Close suite panel","关闭隔板"},
        {"Switch on reading lamp","打开阅读灯"},
        {"Switch off reading lamp","关闭阅读灯"},
        {"Selected heading","选定航向"},
        {"Selected speed","选定速度"},
        {"Selected altitude","选定高度"},
        {"CMD  |  Autopilot","CMD 自动驾驶"},
        {"CMD disconnect","断开自动驾驶"},
        {"Flight deck controls","驾驶舱控制"},
        {"Parking brake","停车刹车"},
        {"Autopilot disconnect","断开自动驾驶"},
        {"Landing gear","起落架"},
        {"Speedbrake","减速板"},
        {"   L +   R -","   左键增加  右键减少"},
        {"   Engage A/P or F/D","   请先接通自动驾驶或飞行指引"},
        {"   Engage CMD first","   请先接通自动驾驶"},
        {"Park on the ground with the landing gear down.","请放下起落架并停稳。"},
        {"Set the parking brake.","请设置停车刹车。"},
        {"Stop engines and close throttle.","请关闭发动机并将油门归零。"},
        {"Stow and deselect the integral stairs first.","请先收起并取消选择内置登机梯。"},
        {"Retract spoilers and centre the controls for the wing exits.","请收回扰流板并将操纵回中后再使用翼上出口。"},
        {"Choose one or more exits.","请选择至少一个出口。"},
        {"Exits locked open. Service slides before departure.","出口锁定在打开位置，出发前请先回收滑梯。"},
        {"Slides repacked. Close doors before engine start.","滑梯已重新打包，启动发动机前请关闭舱门。"},
        {"Reverse requires both mains loaded, 18 m/s forward, idle throttle, engines on and CMD off.","使用反推需要两侧主轮接地、前进速度至少 18 米/秒、慢车油门、发动机运行并关闭自动驾驶。"},
        {"Park on wheels, stop engines, throttle and N1 at zero.","请停稳、关闭发动机并将油门归零，等待 N1 归零。"},
        {"Arm airborne above 30 m with engines on, speed brakes stowed and aircraft control.","升空超过 30 米、发动机运行、减速板收回且飞机可控时才能接通。"},
        {"L RUN","左发供油"},
        {"R RUN","右发供油"},
        {"L CUT","左发断油"},
        {"R CUT","右发断油"},
    };
    internal static bool IsOurs(string value)=>ChineseLabels.ContainsKey(value);
    internal static string T(string value)
    {
        if(!Chinese||string.IsNullOrEmpty(value))return value;
        if(ChineseLabels.TryGetValue(value,out var translated))return translated;
        if(value.StartsWith("Open ",StringComparison.Ordinal))return "打开 "+value.Substring(5);
        if(value.StartsWith("Close ",StringComparison.Ordinal))return "关闭 "+value.Substring(6);
        return value;
    }
}

public sealed partial class RVJet
{
    bool? lastLanguage;
    readonly List<Action> refreshLabels=new List<Action>();
    void RefreshLabels()
    {
        if(lastLanguage==RVText.Chinese)return;
        if(lastLanguage==null){
            foreach(BaseEvent e in Events){
                if(e==null||string.IsNullOrEmpty(e.guiName))continue;
                var entry=e;string name=entry.guiName;
                if(entry.name==nameof(ToggleAirstairs)){
                    refreshLabels.Add(()=>entry.guiName=StairsLabel);
                    continue;
                }
                if(RVText.IsOurs(name))refreshLabels.Add(()=>entry.guiName=RVText.T(name));
            }
            foreach(BaseField f in Fields){
                if(f==null||string.IsNullOrEmpty(f.guiName))continue;
                var entry=f;string name=entry.guiName;
                if(RVText.IsOurs(name))refreshLabels.Add(()=>entry.guiName=RVText.T(name));
            }
            foreach(BaseAction a in Actions){
                if(a==null||string.IsNullOrEmpty(a.guiName))continue;
                var entry=a;string name=entry.guiName;
                if(RVText.IsOurs(name))refreshLabels.Add(()=>entry.guiName=RVText.T(name));
            }
        }
        lastLanguage=RVText.Chinese;
        guideChinese=lastLanguage.Value;
        guideLanguageChosen=true;
        foreach(var update in refreshLabels)update();
    }
}
