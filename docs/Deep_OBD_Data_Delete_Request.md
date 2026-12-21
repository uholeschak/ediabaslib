# Data send by the Deep OBD app
App developer: Ulrich Holeschak  
Play store URL: [https://play.google.com/store/apps/details?id=de.holeschak.bmw_deep_obd](https://play.google.com/store/apps/details?id=de.holeschak.bmw_deep_obd)  
The _Deep OBD app_ could send the following types of data during operation together with an _anonymous app id_:
* _Anonymous_ data (general android device and app information) to check if an app update is available.
* _Anonymous_ data (general android device and app information) explicitly send by the user to request vehicle database extraction.
* _Anonymous_ trace files containing vehicle communication data explicitly send by the user to report a problem.
* Additional information explicitly added by the user to the trace file (e.g. contact email address).
* Coding: All vehicle communication data is send to an external server for coding purposes. Log files of this operation are stored on the server.

## Online translators
If the user selects and configures an online translator in the app (Yandex Translate, Yandex Cloud, DeepL or Google APIs), the following data is sent directly to the selected translation service (not to the app developer):
* The ECU texts to be translated (e.g. fault memory texts).
* Source and target language.
* The API key or service URL entered by the user.

The processing of this data is subject to the terms and privacy policy of the selected translation service.

## On-device translator (Google ML Kit)
If the user selects the on-device translator and gives the consent in the app, the translation library _Google ML Kit_ sends the following data directly to Google (not to the app developer).  
The translated texts are processed on the device only and are not sent.
* Device information (manufacturer, model, Android version) and app information (package name, app version).
* Installation IDs (random identifiers per app installation, not intended to identify the user or the device).
* Usage events (e.g. model download, translation), performance metrics (e.g. translation time) and error codes.
* API configuration: source and target language.
* Country, language and time zone setting of the device (required for the language model download).

The data is used by Google for diagnostics and usage statistics, it is transmitted encrypted and not shared with third parties.  
Details: [ML Kit terms and privacy](https://developers.google.com/ml-kit/terms), [Google privacy policy](https://policies.google.com/privacy)  
Without consent ML Kit is not started and no data is sent. The consent could be withdrawn at any time in the translator settings of the app, the downloaded language models are deleted then.

## Request to delete data
If you want that any of the data mentioned above should be deleted, send an email to:
[ulrich@holeschak.de](mailto:ulrich@holeschak.de)  
Add the following information:
* _Anonymous app id_ from the app main menu.
* Email address if this has been explicitly added to trace data.
* Type of data or all that should be deleted.

The app developer has no access to the data sent to the online translation services or to Google by the on-device translator (Google ML Kit) and can't delete it. To stop this data transfer, disable _Translate ECU text_ in the app menu or withdraw the consent for the on-device translator in the translator settings of the app.
