<script>
	import SettingToggle from '$lib/components/settings/SettingToggle.svelte';
	import SettingMultiToggle from '$lib/components/settings/SettingMultiToggle.svelte';
	import LogoutButton from '$lib/components/settings/LogoutButton.svelte';
</script>

<svelte:head>
	<title>Inställningar</title>
</svelte:head>

<h1 class="text-2xl font-bold">Inställningar</h1>
<SettingMultiToggle title="Språk" options={['Svenska', 'Engelska']} />
<SettingMultiToggle title="Design Mode" options={['Lightmode', 'Darkmode']} />
<SettingMultiToggle title="Tidsformat" options={['Dag', 'Månad']} />
<SettingMultiToggle title="Tidszon" options={['UTC', 'CET', 'EST', 'PST']} />
<SettingMultiToggle title="Veckostart" options={['Måndag', 'Söndag']} />
<SettingMultiToggle title="Rapporteringsformat" options={['Excel', 'PDF', 'CSV']} />

<SettingToggle title="Visa flexibel arbetstid" />
<SettingToggle title="Autosparning" />

<LogoutButton />
