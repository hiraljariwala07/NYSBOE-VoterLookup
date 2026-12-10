:: About: SonarQube_Scan_Auto.bat Version 1.0.2
:: This batch file script will scan for .SLN projects and send the information to our SonarQube cloud portal (http://psqcs1s1.nysboelan.elections.ny.gov:9000/).
:: The script is written to observe the best practices for managing projects. In our case this means:
::		* Using a ServiceAccount shared token to create / execute scans.
::		* Using the batch file location to define scanner path and adding it to TFS so the path conforms to users working folders.
::		* Created permission templates in the server that apply to any project key by using regex .* .
:: How to use:
:: 	1) Users of this script must run it at the root of their project directory where Project .sln resides.
::	2) Users also need the file 'SonarQube_Scan_Properties.txt' in the same directory. That file contains properties for this.
::		a) If this is your first time open the'BlackDuck_Scan_Properties.txt' file.
::			i. Usually you don't need to configure this file but the first time you have to mae sure the appkey is that of the project. 
::			ii. Reseting the token requires the administrator to create a unique service account token.
::			iii. You'll notice the variables are separated by a comma (,) in the format <key>,<value>.
::				example: appkey,<Project-Key-Goes-Here> would change to appkey,My_Project
:: 	2) Double click on the "SonarQube_Scan_Auto.bat" file to load the command prompt.
:: 	3) Follow the prompts on the command line and pay attention to any errors.
:: 	4) You're done.
::
:: Additional Notes:
::		* SonarQube access is granted by the SonarQube administrator.
::		* The script uses a shared token contained therefore any user can execute a scan but not every user can log into SonarQube and review code.
::		* If that shared token is revoked the file will need to be modified.
::		* Do not modified you properties file as it can lead to scan issues.