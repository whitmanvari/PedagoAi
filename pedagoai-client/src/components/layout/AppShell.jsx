import { Outlet } from 'react-router-dom';
import Sidebar from './Sidebar';
import Topbar from './Topbar';
import PedagoFooter from './PedagoFooter';

export default function AppShell() {
  return (
    <div className="pedago-atmosphere flex min-h-screen">
      <Sidebar />
      <div className="flex min-w-0 flex-1 flex-col">
        <Topbar />
        <main className="mx-auto w-full max-w-7xl flex-1 p-4 sm:p-6 lg:p-8">
          <Outlet />
        </main>
        <PedagoFooter />
      </div>
    </div>
  );
}
