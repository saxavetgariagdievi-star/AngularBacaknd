import { bootstrapApplication } from '@angular/platform-browser';
import { provideHttpClient } from '@angular/common/http'; // ← əlavə et
import { appConfig } from './app/app.config';
import { App } from './app/app';

bootstrapApplication(App, {
  ...appConfig,
  providers: [
    ...(appConfig.providers ?? []), // mövcud providers varsa
    provideHttpClient()             // ← HttpClient əlavə olundu
  ]
})
.catch((err) => console.error(err));
