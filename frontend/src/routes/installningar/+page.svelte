<script>
	import SettingToggle from '$lib/components/installning/SettingToggle.svelte';
	import SettingMultiToggle from '$lib/components/installning/SettingMultiToggle.svelte';
	import LogoutButton from '$lib/components/installning/LogoutButton.svelte';
</script>

<div class="mx-auto max-w-2xl space-y-4 p-6">
	<h1 class="text-2xl font-bold">Inställningar</h1>
	<SettingMultiToggle title="Språk" options={['Svenska', 'Engelska']} />
	<SettingMultiToggle title="Design Mode" options={['Lightmode', 'Darkmode']} />
	<SettingMultiToggle title="Tidsformat" options={['Dag', 'Månad']} />
	<SettingMultiToggle title="Tidszon" options={['UTC', 'CET', 'EST', 'PST']} />
	<SettingMultiToggle title="Veckostart" options={['Måndag', 'Söndag']} />
	<SettingMultiToggle title="Rapporteringsformat" options={['Excel', 'PDF', 'CSV']} />
</div>

<div class="mx-auto max-w-2xl space-y-4 p-6">
	<SettingToggle title="Visa flexibel arbetstid" />
	<SettingToggle title="Autosparning" />
</div>

<div>
	<LogoutButton />
</div>
