import { createRoot } from 'react-dom/client'
import App from './app/App.tsx'
import {LoadingProvider} from './providers/loading/loadingProvider.tsx'
import {ErrorProvider} from './providers/error/errorProvider.tsx'

import './index.scss'

createRoot(document.getElementById('root')!).render(
    <LoadingProvider>
        <ErrorProvider>
            <App />
        </ErrorProvider>
    </LoadingProvider>
)
