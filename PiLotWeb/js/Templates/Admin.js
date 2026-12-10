/// safely initialize Namespaces
var PiLot = PiLot || {};
PiLot.Templates = PiLot.Templates || {};

PiLot.Templates.Admin = {

	batteryPage: `
		<div class="contentPadding flexColumn">
			<h1 data-text="battery"></h1>
			<div class="pnlBatteryInfo" hidden>
				<div class="paddingRight flexRowWrap fullWidth" style="max-width:40em; justify-content:space-around;">
					<div class="flexColumn center paddingRight marginBottom veryBigDisplayText" style="width:4em;">
						<span class="icoBattery100 green biggerText" hidden><i class="icon-battery"></i></span>
						<span class="icoBattery066 green biggerText" hidden><i class="icon-battery2"></i></span>
						<span class="icoBattery033 orange biggerText" hidden><i class="icon-battery3"></i></span>
						<span class="icoBattery000 red biggerText" hidden><i class="icon-battery4"></i></span>
						<span><span class="lblPercentage">--</span> %</span>
					</div>
					<div class="flexColumn center paddingRight marginBottom veryBigDisplayText" style="width:5em;">
						<span class="icoUncharging grey biggerText" hidden><i class="icon-time2"></i></span>
						<span class="icoFastCharging blue biggerText" hidden><i class="icon-power"></i><i class="icon-power"></i></span>
						<span class="icoCharging blue biggerText" hidden><i class="icon-power"></i></span>
						<span>
							<div class="pnlHours" hidden><span class="lblHours"></span> h </div>
							<div class="pnlMinutes" hidden><span class="lblMinutes"></span>'</div>
						</span>
					</div>
				</div>
				<div class="paddingRight flexRowWrap fullWidth" style="max-width:40em; justify-content:space-around;">
					<div class="flexColumn marginBottom paddingRight" style="width:8em;" >
						<span class="bold">USB</span>
						<div><span class="lblUsbVoltage col2 inlineBlock">--</span> mV</div>
						<div><span class="lblUsbCurrent col2 inlineBlock">--</span> mA</div>
						<div><span class="lblUsbPower col2 inlineBlock">--</span> mW</div>
					</div>
					<div class="marginBottom paddingRight" style="width:8em;">
						<div class="pnlCellTemplate" hidden>
							<span class="lblCount"></span>: <span class="lblVoltage"></span> mV
						</div>
						<span class="bold">Cells</span>
						<div class="plhCells flexColumn"></div>
					</div>
				</div>
			</div>
			<div class="feedbackBad pnlNoBatteryData marginRight" data-text="noBatteryData" hidden></div>
		</div>
	`,
	
	timePage: `
		<div class="contentPadding">
			<h1 data-text="time"></h1>
			<div class="dataContainerHalf paddingRight marginBottomBig">
				<span class="timeLabel" data-text="clientTime"></span><span id="lblClientTime"></span><br />
				<span class="timeLabel" data-text="clientTimeOffset"></span><span id="lblClientErrorOffset"></span>&nbsp;s<br />
				<span class="timeLabel" data-text="clientUTCOffset"></span><span id="lblClientTimezoneOffset"></span>&nbsp;h<br /><br />
				<span class="timeLabel" data-text="serverTimeUTC"></span><span id="lblServerTime"></span>
				<a href="#" class="lnkSetServerTime marginLeft" data-title="applyClientTime"><i class="icon-loop2"></i></a> <br />
				<br /><br />
				<span class="timeLabel strong" data-text="boatTime"></span><span id="lblBoatTime" class="strong"></span><br />
				<span class="timeLabel" data-text="boatTimeUTCOffset"></span><span id="lblBoatTimeOffset"></span>&nbsp;h<br />
				<span class="timeLabel" data-text="changeBoatTime"></span><a href="#" id="btnMinus">-1 h</a> / <a href="#" id="btnPlus">+1&nbsp;h</a> 
			</div>
			<div class="dataContainerHalf paddingRight marginBottom">
				<canvas id="clockCanvas"></canvas>
			</div>
		</div>
	`,

	systemStatusPage: `
		<div class="contentPadding flexColumn">
			<h1 data-text="systemInfo"></h1>
			<div class="marginBottom" style="max-width:64em;">
				<div class="chartContainer" hidden></div>
				<div class="chartWait" data-text="pleaseWait"></div>
			</div>
			<div class="pnlInfoTemplate flexColumn marginBottom console" hidden>
				<span class="lblCommand bold"></span>
				<span class="lblResult"></span>
			</div>
			<div class="plhInfos marginBottomBig"></div>
		</div>
	`,

	servicesPage: `
		<div class="contentPadding">
			<h1 data-text="services"></h1>
			<div class="plhServices"></div>
		</div>
	`,

	serviceInfo: `
		<div class="marginBottomSmall" style="display:flex">
			<div style="min-width:8.5em;">
				<span class="lblService semiBold"></span><br />
				<button class="btnStart linkButton paddingAllSmall" data-title="serviceStart"><i class="icon-play2 biggerText"></i></button>
				<button class="btnStop linkButton paddingAllSmall" data-title="serviceStop"><i class="icon-stop biggerText"></i></button>
				<button class="btnRestart linkButton paddingAllSmall" data-title="serviceRestart"><i class="icon-loop2 biggerText"></i></button>
			</div>
			<div>
				<span class="lblStatus" data-text="loadingStatus"></span>
			</div>
		</div>
	`,

	shutdownPage: `
		<div class="contentPadding">
			<h1 data-text="shutDown"></h1>
			<div class="feedbackGood pnlAvailable marginRight marginBottom" data-text="pilotAvailable"></div>
			<div class="feedbackWarning pnlShuttingDown marginRight" data-text="pilotShuttingDown" hidden></div>
			<div class="feedbackNeutral pnlUnavailable marginRight marginBottom" data-text="pilotUnavailable" hidden></div>
		</div>
	`,

	wifiPage: `
		<div class="contentPadding">
			<h1 data-text="wifi"></h1>
			<select class="ddlInterface input8 marginBottom" hidden></select>
			<div class="pnlOutput marginBottom marginRight console" style="color:white; background-color:black; height:8em; max-width:54em; padding: 0.5em; 
			border:3px solid; border-color: #333 #bbb #bbb #333; overflow:auto;"></div>
			<div style="text-align:center; max-width:54em;" class="marginRight marginBottom">
				<a href="#" class="lnkRefresh"><i class="icon-loop2"></i></a>
				<i class="icon-hour-glass icoWait" hidden></i>
				<a href="#" class="lnkStatus marginLeft"><i class="icon-info"></i></a>
			</div>
			<div class="pnlNetworkKey dialogPanel" style="width: 21em;" hidden>
				<div class="fullWidth right"><a href="#" class="btnClose marginRightSmall"><i class="icon-cross"></i></a></div>
				<div class="paddingAll">
					<span class="lblDialogTitle block bold marginBottom" data-text="wifiConnectX"></span>
					<div class="marginBottom">
						<span data-text="wifiKey" class="input6 "></span>
						<input type="text" class="tbWifiKey input12" autocomplete="off" value="" />
					</div>
					<button class="btnCancel input6" data-text="cancel"></button>
					<button class="btnConnect input6" data-text="wifiConnect"></button>
				</div>
			</div>
			<div class="plhNetworks marginBottom marginRight" style="max-width: 54em;"></div>
		</div>
	`,

	networkInfo: `
		<div class="lnkNetwork" style="display:flex; border-bottom: 1px dotted #999;">
			<div style="width:2em;">
				<i class="icon-wifi-low icoWeak"></i><i class="icon-wifi-mid icoMedium"></i><i class="icon-wifi-full icoStrong"></i>
			</div>
			<a class="lnkName blockLink" href="#" style="flex-grow:1; padding: 0.125em 0.25em;" data-title="wifiConnect"></a>
			<div style="min-width:4.5em; text-align:right;">
				<i class="icon-checkmark icoConnected marginRight" data-title="wifiConnected"></i><a class="lnkForget" href="#" data-title="wifiForget"><i class="icon-cross"></i></a>
			</div>
		</div>
	`,

	wifiIcon: `
		<div class="vCenter">
			<a data-title="wifiStatusConnected" class="icoWiFiInternet icon green" href="#" hidden><i class="icon-connection"></i></a>
			<a data-title="wifiStatusNoInternet" class="icoWiFiConnected icon orange" href="#" hidden><i class="icon-connection"></i></a>
		</div>
	`,

	logFilePage: `
		<div class="contentPadding marginRight">
			<h1 data-text="logfiles"></h1>
			<div style="border:1px solid #666; font-family: Lucida Console;" class="divLogFile fullWidth marginBottom" hidden>
				<div class="fullWidth paddingAll bgLight" style="display:flex; justify-content:space-between" >
					<span class="lblFilename"></span>
					<a href="#" class="lnkCloseLogFile"><i class="icon-cross"></i></a>
				</div>
				<div class="divContent paddingAll logfile"></div>
			</div>
			<div class="divLogFilesList">
				<table class="tblLogFiles dgTable marginBottom">
					<tr class="dgHeader">
						<th data-text="filename"></th>
						<th class="right" data-text="dateUTC"></th>
						<th class="right" data-text="kb"></th>
						<th class="right" data-text="delete"></th>
					<tr>
					<tr class="trTemplate">
						<td class="tdFilename"><a href="#" class="lnkFile"></a></td>
						<td class="tdDate right"></td>
						<td class="tdBytes right"></td>
						<td class="right"><a class="lnkDelete biggerText marginRightSmall"><i class="icon-trashcan"></i></a></td>
					</tr>
				</table>
				<div class="divPaging paging marginBottom" hidden></div>
			</div>
		</div>
	` 
}