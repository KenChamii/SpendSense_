from pathlib import Path

patches = {
    'src/app/app.scss': (
        "// Global layout shell — component-level styles live in their own .scss files.\n:host {\n  display: block;\n  min-height: 100vh;\n}\n",
        "// Global layout shell — component-level styles live in their own .scss files.\n:host {\n  display: block;\n  min-height: 100vh;\n  background: transparent;\n}\n\nmain.app-content {\n  max-width: 1320px;\n  margin: 0 auto;\n  padding: 1rem 1rem 2rem;\n}\n\n@media (max-width: 1024px) {\n  main.app-content {\n    padding: 1rem 0.75rem 1.5rem;\n  }\n}\n\n@media (max-width: 640px) {\n  main.app-content {\n    padding: 0.75rem 0.75rem 1.25rem;\n  }\n}\n"
    ),
    'src/app/app.html': (
        "@if (auth.isLoggedIn()) {\n  <app-navbar />\n}\n<router-outlet />\n",
        "@if (auth.isLoggedIn()) {\n  <app-navbar />\n}\n<main class=\"app-content animate-enter\">\n  <router-outlet />\n</main>\n"
    ),
    'src/app/shared/components/navbar/navbar.component.scss': (
        ".navbar {\n  display: flex;\n  align-items: center;\n  justify-content: space-between;\n  padding: 0.75rem 1.5rem;\n  box-shadow: 0 1px 4px rgba(0, 0, 0, 0.1);\n  background-color: var(--surface-card);\n\n  &__brand-links {\n    display: flex;\n    align-items: center;\n    gap: 1.5rem;\n  }\n\n  &__brand {\n    font-size: 1.25rem;\n    font-weight: 700;\n    color: var(--primary-color);\n  }\n\n  &__link {\n    color: var(--text-color);\n    text-decoration: none;\n    font-size: 0.95rem;\n\n    &.active {\n      font-weight: 700;\n    }\n\n    &:hover {\n      color: var(--primary-color);\n    }\n  }\n}\n",
        ".navbar {\n  display: flex;\n  align-items: center;\n  justify-content: space-between;\n  gap: 1rem;\n  flex-wrap: wrap;\n  padding: 1rem 1.5rem;\n  border-radius: 18px;\n  background-color: rgba(255, 255, 255, 0.92);\n  border: 1px solid rgba(15, 23, 42, 0.06);\n  box-shadow: var(--shadow-soft);\n  position: sticky;\n  top: 16px;\n  z-index: 20;\n  backdrop-filter: blur(12px);\n}\n\n.navbar__brand-links {\n  display: flex;\n  align-items: center;\n  gap: 1.25rem;\n  flex-wrap: wrap;\n}\n\n.navbar__brand {\n  font-size: 1.3rem;\n  font-weight: 800;\n  letter-spacing: -0.03em;\n  color: var(--primary-color);\n}\n\n.navbar__link {\n  color: var(--text-color-secondary);\n  text-decoration: none;\n  font-size: 0.95rem;\n  padding: 0.45rem 0;\n  transition: color var(--transition-fast), transform var(--transition-fast);\n}\n\n.navbar__link.active,\n.navbar__link:hover {\n  color: var(--primary-color);\n  transform: translateY(-1px);\n}\n\n@media (max-width: 768px) {\n  .navbar {\n    justify-content: center;\n    padding: 1rem;\n  }\n\n  .navbar__brand-links {\n    justify-content: center;\n  }\n}\n"
    ),
    'src/app/features/dashboard/dashboard.component.scss': (
        ".dashboard {\n  padding: 1.5rem;\n\n  &__title {\n    margin: 0 0 1.5rem;\n  }\n\n  &__summary {\n    display: grid;\n    grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));\n    gap: 1rem;\n    margin-bottom: 1.5rem;\n  }\n\n  &__charts {\n    display: grid;\n    grid-template-columns: repeat(auto-fit, minmax(300px, 1fr));\n    gap: 1rem;\n  }\n}\n\n.summary-label {\n  display: block;\n  color: var(--text-color-secondary);\n  font-size: 0.9rem;\n  margin-bottom: 0.5rem;\n}\n\n.summary-value {\n  margin: 0;\n  font-size: 1.5rem;\n  font-weight: 700;\n\n  &--income { color: #4CAF50; }\n  &--expense { color: #f44336; }\n}\n",
        ".dashboard {\n  padding: 1.5rem 0 0;\n}\n\n.dashboard__title {\n  margin: 0 0 1.5rem;\n  font-size: clamp(2rem, 2.5vw, 2.4rem);\n  letter-spacing: -0.035em;\n}\n\n.dashboard__summary {\n  display: grid;\n  grid-template-columns: repeat(auto-fit, minmax(220px, 1fr));\n  gap: 1rem;\n  margin-bottom: 1.75rem;\n}\n\n.dashboard__charts {\n  display: grid;\n  grid-template-columns: repeat(auto-fit, minmax(320px, 1fr));\n  gap: 1rem;\n}\n\n.dashboard-card {\n  border-radius: 24px;\n  background: var(--surface-card);\n  border: 1px solid rgba(15, 23, 42, 0.06);\n  box-shadow: var(--shadow-soft);\n  padding: 1.5rem;\n  min-height: 170px;\n  display: flex;\n  flex-direction: column;\n  justify-content: space-between;\n}\n\n.summary-label {\n  display: block;\n  color: var(--text-color-secondary);\n  font-size: 0.95rem;\n  margin-bottom: 0.9rem;\n}\n\n.summary-value {\n  margin: 0;\n  font-size: 2.1rem;\n  font-weight: 800;\n  letter-spacing: -0.03em;\n}\n\n.summary-value--income {\n  color: #16a34a;\n}\n\n.summary-value--expense {\n  color: #dc2626;\n}\n\n.p-card {\n  border-radius: 24px !important;\n}\n\n.p-card .p-card-header {\n  font-weight: 700;\n  padding-bottom: 0.75rem;\n}\n\n@media (max-width: 700px) {\n  .dashboard__charts {\n    grid-template-columns: 1fr;\n  }\n}\n"
    )
}

for relpath, (old, new) in patches.items():
    path = Path(relpath)
    if not path.exists():
        raise FileNotFoundError(f"Missing {relpath}")
    text = path.read_text(encoding='utf-8')
    if old not in text:
        raise ValueError(f"No match for {relpath}")
    path.write_text(text.replace(old, new), encoding='utf-8')

service_path = Path('src/app/core/services/transaction.service.ts')
service_text = service_path.read_text(encoding='utf-8')
service_old = "import { Transaction, TransactionRequest, Category } from '../models/transaction.model';\n\n@Injectable({ providedIn: 'root' })\nexport class TransactionService {\n  private url = `${environment.apiUrl}/transactions`;\n  constructor(private http: HttpClient) {}\n\n  getAll() { return this.http.get<Transaction[]>(this.url); }\n  create(payload: TransactionRequest) { return this.http.post<{ id: number }>(this.url, payload); }\n  delete(id: number) { return this.http.delete<void>(`${this.url}/${id}`); }\n  getCategories() { return this.http.get<Category[]>(`${environment.apiUrl}/categories`); }\n}"
service_new = "import { Transaction, TransactionRequest, Category } from '../models/transaction.model';\nimport { Observable, shareReplay } from 'rxjs';\n\n@Injectable({ providedIn: 'root' })\nexport class TransactionService {\n  private url = `${environment.apiUrl}/transactions`;\n  private transactions$: Observable<Transaction[]> | null = null;\n  private categories$: Observable<Category[]> | null = null;\n  constructor(private http: HttpClient) {}\n\n  getAll() {\n    if (!this.transactions$) {\n      this.transactions$ = this.http.get<Transaction[]>(this.url).pipe(\n        shareReplay({ bufferSize: 1, refCount: true })\n      );\n    }\n    return this.transactions$;\n  }\n\n  create(payload: TransactionRequest) {\n    this.transactions$ = null;\n    return this.http.post<{ id: number }>(this.url, payload);\n  }\n\n  delete(id: number) {\n    this.transactions$ = null;\n    return this.http.delete<void>(`${this.url}/${id}`);\n  }\n\n  getCategories() {\n    if (!this.categories$) {\n      this.categories$ = this.http.get<Category[]>(`${environment.apiUrl}/categories`).pipe(\n        shareReplay({ bufferSize: 1, refCount: true })\n      );\n    }\n    return this.categories$;\n  }\n}"
if service_old not in service_text:
    raise ValueError('No match for transaction.service.ts')
service_path.write_text(service_text.replace(service_old, service_new), encoding='utf-8')
print('PATCHES APPLIED')
